using Application.Ports;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetCommunityPostsUseCase : IGetCommunityPostsUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGetCommunityPostsFacade getCommunityPostsFacade;

    public GetCommunityPostsUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGetCommunityPostsFacade getCommunityPostsFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.getCommunityPostsFacade = getCommunityPostsFacade;
    }

    public async Task<PagedResult<CommunityPostResponse>> HandleAsync(
        Guid accountId,
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        return await getCommunityPostsFacade.HandleAsync(
            communityId,
            userId.Value,
            page,
            cancellationToken);
    }
}
