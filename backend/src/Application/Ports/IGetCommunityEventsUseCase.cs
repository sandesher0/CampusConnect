using SharedKernel.Constants;
using SharedKernel.Response;

namespace Application.Ports;

public interface IGetCommunityEventsUseCase
{
    Task<PagedResult<EventSummaryResponse>> HandleAsync(
        Guid accountId,
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken);
}
