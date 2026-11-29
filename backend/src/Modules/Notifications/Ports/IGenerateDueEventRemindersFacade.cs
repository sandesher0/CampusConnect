namespace Modules.Notifications.Ports;

public interface IGenerateDueEventRemindersFacade
{
    Task HandleAsync(Guid userId, CancellationToken cancellationToken);
}
