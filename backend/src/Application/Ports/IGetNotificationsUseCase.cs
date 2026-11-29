using SharedKernel.Constants;
using SharedKernel.Response;

namespace Application.Ports;

public interface IGetNotificationsUseCase
{
    Task<PagedResult<NotificationResponse>> HandleAsync(
        Guid accountId,
        bool unreadOnly,
        PageRequest page,
        CancellationToken cancellationToken);
}
