using SharedKernel.Response;

namespace Application.Ports;

public interface IGetUnreadNotificationCountUseCase
{
    Task<UnreadNotificationCountResponse> HandleAsync(
        Guid accountId,
        CancellationToken cancellationToken);
}
