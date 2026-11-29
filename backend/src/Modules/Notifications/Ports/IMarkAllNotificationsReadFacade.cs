namespace Modules.Notifications.Ports;

public interface IMarkAllNotificationsReadFacade
{
    Task HandleAsync(Guid userId, CancellationToken cancellationToken);
}
