using SharedKernel.Constants;
using SharedKernel.Response;

namespace Modules.Notifications.Ports;

public interface IGetNotificationPageFacade
{
    Task<PagedResult<NotificationResponse>> HandleAsync(
        Guid userId,
        bool unreadOnly,
        PageRequest page,
        CancellationToken cancellationToken);
}
