namespace Modules.Notifications.Ports;

public interface IGetUnreadNotificationCountFacade
{
    Task<int> HandleAsync(Guid userId, CancellationToken cancellationToken);
}
