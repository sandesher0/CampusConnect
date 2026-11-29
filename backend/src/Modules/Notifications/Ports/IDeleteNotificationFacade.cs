namespace Modules.Notifications.Ports;

public interface IDeleteNotificationFacade
{
    Task HandleAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken);
}
