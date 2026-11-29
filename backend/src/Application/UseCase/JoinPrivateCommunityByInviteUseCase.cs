using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using Modules.Notifications.Constants;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Application.UseCase;

public class JoinPrivateCommunityByInviteUseCase : IJoinPrivateCommunityByInviteUseCase
{
    private const string InviteJoinLockScope = "Communities.Invite.Join";

    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IJoinPrivateCommunityByInviteFacade joinPrivateCommunityByInviteFacade;
    private readonly IGetCommunityAudienceFacade getCommunityAudienceFacade;
    private readonly IPublishNotificationsFacade publishNotificationsFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<JoinPrivateCommunityByInviteUseCase> logger;

    public JoinPrivateCommunityByInviteUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IJoinPrivateCommunityByInviteFacade joinPrivateCommunityByInviteFacade,
        IGetCommunityAudienceFacade getCommunityAudienceFacade,
        IPublishNotificationsFacade publishNotificationsFacade,
        IUnitOfWork unitOfWork,
        ILogger<JoinPrivateCommunityByInviteUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.joinPrivateCommunityByInviteFacade = joinPrivateCommunityByInviteFacade;
        this.getCommunityAudienceFacade = getCommunityAudienceFacade;
        this.publishNotificationsFacade = publishNotificationsFacade;
        this.unitOfWork = unitOfWork;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid accountId, string inviteToken, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (!Guid.TryParse(inviteToken, out var inviteResourceId))
            {
                throw new InvalidInviteException();
            }

            await unitOfWork.AcquireAdvisoryLockAsync(InviteJoinLockScope, inviteResourceId, ct);
            var joinResult = await joinPrivateCommunityByInviteFacade.HandleAsync(inviteToken, userId.Value, ct);

            await PublishJoinRequestedNotificationAsync(joinResult, userId.Value, ct);

            await unitOfWork.SaveChangesAsync(ct);
        }, cancellationToken);

        logger.LogInformation(
            "Private community invite redeemed. AccountId={AccountId}, UserId={UserId}",
            accountId,
            userId);
    }

    private async Task PublishJoinRequestedNotificationAsync(
        CommunityInviteJoinResult joinResult,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var audience = await getCommunityAudienceFacade.HandleAsync(
            joinResult.CommunityId,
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
                Type: NotificationType.CommunityJoinRequested,
                ActorUserId: userId,
                CommunityId: joinResult.CommunityId,
                EventId: null,
                Title: NotificationTemplates.CommunityJoinRequestedTitle,
                Message: NotificationTemplates.CommunityJoinRequestedMessage(joinResult.CommunityName)))
            .ToList();

        await publishNotificationsFacade.HandleAsync(drafts, cancellationToken);
    }
}
