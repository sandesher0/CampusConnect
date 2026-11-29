using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Interfaces;
using SharedKernel.Response;

namespace Modules.Communities.Ports;

public interface ICommunityPostRepository : IBaseRepository<CommunityPostEntity>
{
    Task<PagedResult<CommunityPostEntity>> GetByCommunityIdAsync(
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken);
}

public interface ICreateCommunityPostFacade
{
    Task HandleAsync(
        Guid communityId,
        Guid userId,
        string content,
        CancellationToken cancellationToken);
}

public interface IGetCommunityPostsFacade
{
    Task<PagedResult<CommunityPostResponse>> HandleAsync(
        Guid communityId,
        Guid userId,
        PageRequest page,
        CancellationToken cancellationToken);
}
