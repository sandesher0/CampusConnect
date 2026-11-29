using Modules.Notifications.Domain;

namespace Application.Ports;

public interface IUpdateNotificationPreferencesUseCase
{
    Task HandleAsync(
        Guid accountId,
        IReadOnlyList<NotificationPreferenceUpdate> preferences,
        CancellationToken cancellationToken);
}
