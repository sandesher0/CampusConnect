using SharedKernel.Response;

namespace Modules.Notifications.Ports;

public interface IGetNotificationPreferencesFacade
{
    Task<IReadOnlyList<NotificationPreferenceResponse>> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken);
}
