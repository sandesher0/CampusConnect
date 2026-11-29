namespace Modules.Notifications.Ports;

public interface IMarkNotificationReadFacade
{
    Task HandleAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken);
}
