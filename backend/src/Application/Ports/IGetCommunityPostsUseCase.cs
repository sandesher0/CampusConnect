using SharedKernel.Constants;
using SharedKernel.Response;

namespace Application.Ports;

public interface IGetCommunityPostsUseCase
{
    Task<PagedResult<CommunityPostResponse>> HandleAsync(
        Guid accountId,
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken);
}
