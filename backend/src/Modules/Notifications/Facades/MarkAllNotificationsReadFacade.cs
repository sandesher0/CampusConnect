using Microsoft.Extensions.Logging;
using Modules.Notifications.Ports;

namespace Modules.Notifications.Facades;

public class MarkAllNotificationsReadFacade : IMarkAllNotificationsReadFacade
{
    private readonly INotificationRepository notificationRepository;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<MarkAllNotificationsReadFacade> logger;

    public MarkAllNotificationsReadFacade(
        INotificationRepository notificationRepository,
        TimeProvider timeProvider,
        ILogger<MarkAllNotificationsReadFacade> logger)
    {
        this.notificationRepository = notificationRepository;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var updated = await notificationRepository.MarkAllReadAsync(
            userId,
            timeProvider.GetUtcNow(),
            cancellationToken);

        logger.LogInformation(
            "Marked {NotificationCount} notifications as read for UserId={UserId}",
            updated,
            userId);
    }
}
