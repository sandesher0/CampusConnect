using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Application.UseCase;

public class JoinPrivateCommunityByInviteUseCase : IJoinPrivateCommunityByInviteUseCase
{
    private const string InviteJoinLockScope = "Communities.Invite.Join";

    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IJoinPrivateCommunityByInviteFacade joinPrivateCommunityByInviteFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<JoinPrivateCommunityByInviteUseCase> logger;

    public JoinPrivateCommunityByInviteUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IJoinPrivateCommunityByInviteFacade joinPrivateCommunityByInviteFacade,
        IUnitOfWork unitOfWork,
        ILogger<JoinPrivateCommunityByInviteUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.joinPrivateCommunityByInviteFacade = joinPrivateCommunityByInviteFacade;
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
            await joinPrivateCommunityByInviteFacade.HandleAsync(inviteToken, userId.Value, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, cancellationToken);

        logger.LogInformation(
            "Private community invite redeemed. AccountId={AccountId}, UserId={UserId}",
            accountId,
            userId);
    }
}
