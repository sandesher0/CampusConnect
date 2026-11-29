using Application.Domain;
using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using Modules.Events.Policies;
using Modules.Events.Ports;
using Modules.Notifications.Constants;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using Application.Mapper.ToModuleDomain;
using Modules.Users.Ports;
using SharedKernel.Domain;
using SharedKernel.Constants;

namespace Application.UseCase;

public class CreateEventUseCase : ICreateEventUseCase
{
    private readonly IGetUserIdByAccountIdFacade userIdByAccountIdFacade;
    private readonly ILogger<CreateEventUseCase> logger;
    private readonly IEnsureCanCreateEventFacade ensureCanCreateEventFacade;
    private readonly IEventCreationPolicy eventCreationPolicy;
    private readonly ICreateEventFacade createEventFacade;
    private readonly IGetUserPlanLimitFacade getUserPlanLimitFacade;
    private readonly IGetActiveCommunityMembersFacade getActiveCommunityMembersFacade;
    private readonly IPublishNotificationsFacade publishNotificationsFacade;
    private readonly IUnitOfWork unitOfWork;

    public CreateEventUseCase(
            IGetUserIdByAccountIdFacade userIdByAccountIdFacade,
            IEnsureCanCreateEventFacade ensureCanCreateEventFacade,
            IEventCreationPolicy eventCreationPolicy,
            ILogger<CreateEventUseCase> logger,
            ICreateEventFacade createEventFacade,
            IGetUserPlanLimitFacade getUserPlanLimitFacade,
            IGetActiveCommunityMembersFacade getActiveCommunityMembersFacade,
            IPublishNotificationsFacade publishNotificationsFacade,
            IUnitOfWork unitOfWork)
    {
        this.userIdByAccountIdFacade = userIdByAccountIdFacade;
        this.ensureCanCreateEventFacade = ensureCanCreateEventFacade;
        this.eventCreationPolicy = eventCreationPolicy;
        this.logger = logger;
        this.createEventFacade = createEventFacade;
        this.getUserPlanLimitFacade = getUserPlanLimitFacade;
        this.getActiveCommunityMembersFacade = getActiveCommunityMembersFacade;
        this.publishNotificationsFacade = publishNotificationsFacade;
        this.unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
     Event domain,
     Guid accountId,
     CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Creating event for account {AccountId} in community {CommunityId}",
            accountId,
            domain.CommunityId);

        Guid? userId = await userIdByAccountIdFacade.HandleAsync(
            accountId,
            cancellationToken);

        if (userId is null)
        {
            logger.LogWarning(
                "Event creation failed because account {AccountId} was not found",
                accountId);

            throw new AccountNotFoundException(accountId);
        }

        await ensureCanCreateEventFacade.HandleAsync(
            domain.CommunityId,
            userId.Value,
            cancellationToken);

        var policyResult = await eventCreationPolicy.EvaluateAsync(userId.Value, cancellationToken);
        if (!policyResult.Succeeded)
        {
            throw new PlanLimitExceededException(policyResult.LimitKey!, policyResult.Limit!.Value);
        }

        var planLimit = await getUserPlanLimitFacade.GetUserPlanLimitAsync(userId.Value, cancellationToken);

        var eventCapacityLimit = planLimit
            .SingleOrDefault(p => p.LimitKey == LimitKeys.EventsMaxCapacity);

        if (eventCapacityLimit?.Value is not int eventMaxCapacity)
        {
            throw new InvalidOperationException(
                $"Event max capacity limit is missing or invalid for user {userId.Value}.");
        }

        var eventId = await createEventFacade.HandleAsync(
            EventToEventsDomainMapper.ToDomain(domain, domain.CommunityId, userId.Value, eventMaxCapacity),
            cancellationToken);

        await PublishNewEventNotificationsAsync(eventId, domain, userId.Value, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Event {EventId} created successfully by user {UserId} " +
            "in community {CommunityId}",
            eventId,
            userId.Value,
            domain.CommunityId);
    }

    private async Task PublishNewEventNotificationsAsync(
        Guid eventId,
        Application.Domain.Event domain,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var members = await getActiveCommunityMembersFacade.HandleAsync(
            domain.CommunityId,
            cancellationToken);

        if (members.UserIds.Count == 0)
        {
            return;
        }

        var drafts = members.UserIds
            .Distinct()
            .Select(recipientUserId => new NotificationDraft(
                RecipientUserId: recipientUserId,
                Type: NotificationType.NewCommunityEvent,
                ActorUserId: userId,
                CommunityId: domain.CommunityId,
                EventId: eventId,
                Title: NotificationTemplates.NewCommunityEventTitle,
                Message: NotificationTemplates.NewCommunityEventMessage(domain.Title, members.CommunityName)))
            .ToList();

        await publishNotificationsFacade.HandleAsync(drafts, cancellationToken);
    }
}