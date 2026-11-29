using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using Modules.Notifications.Constants;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Application.UseCase;

public class ApprovePrivateCommunityMemberUseCase : IApprovePrivateCommunityMemberUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IApprovePrivateCommunityMemberFacade approvePrivateCommunityMemberFacade;
    private readonly IPublishNotificationsFacade publishNotificationsFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<ApprovePrivateCommunityMemberUseCase> logger;

    public ApprovePrivateCommunityMemberUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IApprovePrivateCommunityMemberFacade approvePrivateCommunityMemberFacade,
        IPublishNotificationsFacade publishNotificationsFacade,
        IUnitOfWork unitOfWork,
        ILogger<ApprovePrivateCommunityMemberUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.approvePrivateCommunityMemberFacade = approvePrivateCommunityMemberFacade;
        this.publishNotificationsFacade = publishNotificationsFacade;
        this.unitOfWork = unitOfWork;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid accountId, Guid communityId, Guid memberId, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        var approvedMember = await approvePrivateCommunityMemberFacade.HandleAsync(
            communityId,
            userId.Value,
            memberId,
            cancellationToken);

        await publishNotificationsFacade.HandleAsync(
            [
                new NotificationDraft(
                    RecipientUserId: approvedMember.RequesterUserId,
                    Type: NotificationType.CommunityMemberApproved,
                    ActorUserId: userId.Value,
                    CommunityId: approvedMember.CommunityId,
                    EventId: null,
                    Title: NotificationTemplates.CommunityMemberApprovedTitle,
                    Message: NotificationTemplates.CommunityMemberApprovedMessage(approvedMember.CommunityName))
            ],
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Private community member approved. AccountId={AccountId}, UserId={UserId}, CommunityId={CommunityId}, MemberId={MemberId}",
            accountId,
            userId,
            communityId,
            memberId);
    }
}
