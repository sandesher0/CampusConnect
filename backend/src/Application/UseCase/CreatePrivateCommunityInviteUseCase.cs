using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using SharedKernel.Response;

namespace Application.UseCase;

public class CreatePrivateCommunityInviteUseCase : ICreatePrivateCommunityInviteUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly ICreatePrivateCommunityInviteFacade createPrivateCommunityInviteFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<CreatePrivateCommunityInviteUseCase> logger;

    public CreatePrivateCommunityInviteUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        ICreatePrivateCommunityInviteFacade createPrivateCommunityInviteFacade,
        IUnitOfWork unitOfWork,
        ILogger<CreatePrivateCommunityInviteUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.createPrivateCommunityInviteFacade = createPrivateCommunityInviteFacade;
        this.unitOfWork = unitOfWork;
        this.logger = logger;
    }

    public async Task<PrivateCommunityInviteResponse> HandleAsync(Guid accountId, Guid communityId, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        var response = await createPrivateCommunityInviteFacade.HandleAsync(communityId, userId.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Private community invite created. AccountId={AccountId}, UserId={UserId}, CommunityId={CommunityId}",
            accountId,
            userId,
            communityId);

        return response;
    }
}
