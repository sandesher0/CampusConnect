using Modules.Notifications.Domain;

namespace Modules.Notifications.Ports;

public interface IGetDueEventRemindersFacade
{
    Task<IReadOnlyList<DueEventReminder>> HandleAsync(
        Guid userId,
        DateTimeOffset now,
        TimeSpan window,
        CancellationToken cancellationToken);
}
