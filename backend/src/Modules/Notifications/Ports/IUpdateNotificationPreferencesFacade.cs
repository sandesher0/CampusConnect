using Modules.Notifications.Domain;

namespace Modules.Notifications.Ports;

public interface IUpdateNotificationPreferencesFacade
{
    Task HandleAsync(
        Guid userId,
        IReadOnlyList<NotificationPreferenceUpdate> updates,
        CancellationToken cancellationToken);
}
