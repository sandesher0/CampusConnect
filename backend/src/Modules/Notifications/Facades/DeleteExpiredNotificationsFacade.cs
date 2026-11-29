using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Modules.Notifications.Options;
using Modules.Notifications.Ports;

namespace Modules.Notifications.Facades;

public class DeleteExpiredNotificationsFacade : IDeleteExpiredNotificationsFacade
{
    private readonly INotificationRepository notificationRepository;
    private readonly IOptions<NotificationOptions> options;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<DeleteExpiredNotificationsFacade> logger;

    public DeleteExpiredNotificationsFacade(
        INotificationRepository notificationRepository,
        IOptions<NotificationOptions> options,
        TimeProvider timeProvider,
        ILogger<DeleteExpiredNotificationsFacade> logger)
    {
        this.notificationRepository = notificationRepository;
        this.options = options;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var cutoff = timeProvider.GetUtcNow().Subtract(options.Value.RetentionPeriod);
        var deleted = await notificationRepository.DeleteOldAsync(userId, cutoff, cancellationToken);

        if (deleted > 0)
        {
            logger.LogInformation(
                "Deleted {NotificationCount} expired notifications for UserId={UserId}",
                deleted,
                userId);
        }
    }
}
