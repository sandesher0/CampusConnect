using Modules.Notifications.Domain;

namespace Modules.Notifications.Ports;

public interface IPublishNotificationsFacade
{
    Task HandleAsync(
        IReadOnlyCollection<NotificationDraft> drafts,
        CancellationToken cancellationToken);
}
