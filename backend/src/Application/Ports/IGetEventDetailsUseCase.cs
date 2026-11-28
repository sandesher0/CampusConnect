using SharedKernel.Response;

namespace Application.Ports;

public interface IGetEventDetailsUseCase
{
    Task<EventDetailResponse> HandleAsync(Guid accountId, Guid eventId, CancellationToken cancellationToken);
}
