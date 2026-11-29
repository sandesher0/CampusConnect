using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Facades;
using Modules.Communities.Ports;
using Modules.Notifications.Constants;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Application.UseCase;

public class JoinPublicCommunityUseCase : IJoinPublicCommunityUseCase
{
    private const string JoinLockScope = "Communities.Join";

    private readonly IJoinPublicCommunityFacade joinPublicCommunityFacade;
    private readonly ICommunityMembershipEligibilityFacade communityMembershipEligibilityFacade;
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGetCommunityAudienceFacade getCommunityAudienceFacade;
    private readonly IPublishNotificationsFacade publishNotificationsFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<JoinPublicCommunityUseCase> logger;

    public JoinPublicCommunityUseCase(
        IJoinPublicCommunityFacade joinPublicCommunityFacade,
        ICommunityMembershipEligibilityFacade communityMembershipEligibilityFacade,
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGetCommunityAudienceFacade getCommunityAudienceFacade,
        IPublishNotificationsFacade publishNotificationsFacade,
        IUnitOfWork unitOfWork,
        ILogger<JoinPublicCommunityUseCase> logger)
    {
        this.joinPublicCommunityFacade = joinPublicCommunityFacade;
        this.communityMembershipEligibilityFacade = communityMembershipEligibilityFacade;
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.getCommunityAudienceFacade = getCommunityAudienceFacade;
        this.publishNotificationsFacade = publishNotificationsFacade;
        this.unitOfWork = unitOfWork;
        this.logger = logger;
    }

    public async Task HandleAsync(
        Guid accountId,
        Guid communityId,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Starting join community request for account {AccountId} and community {CommunityId}",
            accountId,
            communityId);

        var userId = await getUserIdByAccountIdFacade.HandleAsync(
            accountId,
            cancellationToken);

        if (userId is null)
        {
            logger.LogWarning(
                "Unable to join community. User not found for account {AccountId}",
                accountId);

            throw new AccountNotFoundException(accountId);
        }

        logger.LogDebug(
            "Resolved account {AccountId} to user {UserId}",
            accountId,
            userId.Value);

        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await unitOfWork.AcquireAdvisoryLockAsync(JoinLockScope, communityId, ct);

            await communityMembershipEligibilityFacade.HandleAsync(
                communityId,
                userId.Value,
                ct);

            logger.LogDebug(
                "User {UserId} is eligible to join community {CommunityId}",
                userId.Value,
                communityId);

            await joinPublicCommunityFacade.HandleAsync(
                communityId,
                userId.Value,
                ct);

            await PublishJoinNotificationsAsync(communityId, userId.Value, ct);

            await unitOfWork.SaveChangesAsync(ct);
        }, cancellationToken);

        logger.LogInformation(
            "User {UserId} successfully joined community {CommunityId}",
            userId.Value,
            communityId);
    }

    private async Task PublishJoinNotificationsAsync(
        Guid communityId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var audience = await getCommunityAudienceFacade.HandleAsync(
            communityId,
            cancellationToken);

        var recipients = audience.OfficerUserIds
            .Append(audience.OwnerUserId)
            .Where(recipientUserId => recipientUserId != Guid.Empty)
            .Distinct()
            .ToList();

        if (recipients.Count == 0)
        {
            return;
        }

        var drafts = recipients
            .Select(recipientUserId => new NotificationDraft(
                RecipientUserId: recipientUserId,
                Type: NotificationType.CommunityMemberJoined,
                ActorUserId: userId,
                CommunityId: communityId,
                EventId: null,
                Title: NotificationTemplates.CommunityMemberJoinedTitle,
                Message: NotificationTemplates.CommunityMemberJoinedMessage(audience.CommunityName)))
            .ToList();

        if (audience.ActiveMemberCount + 1 >= audience.MaximumMembers)
        {
            drafts.AddRange(recipients.Select(recipientUserId => new NotificationDraft(
                RecipientUserId: recipientUserId,
                Type: NotificationType.CommunityMemberLimitReached,
                ActorUserId: userId,
                CommunityId: communityId,
                EventId: null,
                Title: NotificationTemplates.CommunityMemberLimitReachedTitle,
                Message: NotificationTemplates.CommunityMemberLimitReachedMessage(audience.CommunityName))));
        }

        await publishNotificationsFacade.HandleAsync(drafts, cancellationToken);
    }
}
