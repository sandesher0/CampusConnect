using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Application.UseCase;

public class ApprovePrivateCommunityMemberUseCase : IApprovePrivateCommunityMemberUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IApprovePrivateCommunityMemberFacade approvePrivateCommunityMemberFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<ApprovePrivateCommunityMemberUseCase> logger;

    public ApprovePrivateCommunityMemberUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IApprovePrivateCommunityMemberFacade approvePrivateCommunityMemberFacade,
        IUnitOfWork unitOfWork,
        ILogger<ApprovePrivateCommunityMemberUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.approvePrivateCommunityMemberFacade = approvePrivateCommunityMemberFacade;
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

        await approvePrivateCommunityMemberFacade.HandleAsync(communityId, userId.Value, memberId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Private community member approved. AccountId={AccountId}, UserId={UserId}, CommunityId={CommunityId}, MemberId={MemberId}",
            accountId,
            userId,
            communityId,
            memberId);
    }
}
