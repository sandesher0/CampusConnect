using SharedKernel.Constants;
using SharedKernel.Response;

namespace Application.Ports;

public interface IGetCommunityDetailsUseCase
{
    Task<CommunityDetailResponse> HandleAsync(Guid accountId, Guid communityId, PageRequest page, CancellationToken cancellationToken);
}
