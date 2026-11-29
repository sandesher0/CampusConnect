namespace Modules.Notifications.Ports;

public interface IDeleteExpiredNotificationsFacade
{
    Task HandleAsync(Guid userId, CancellationToken cancellationToken);
}
