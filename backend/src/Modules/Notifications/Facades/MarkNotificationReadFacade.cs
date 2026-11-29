using Microsoft.Extensions.Logging;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Modules.Notifications.Facades;

public class MarkNotificationReadFacade : IMarkNotificationReadFacade
{
    private readonly INotificationRepository notificationRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<MarkNotificationReadFacade> logger;

    public MarkNotificationReadFacade(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<MarkNotificationReadFacade> logger)
    {
        this.notificationRepository = notificationRepository;
        this.unitOfWork = unitOfWork;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken)
    {
        var notification = await notificationRepository.GetByIdForRecipientAsync(
            notificationId,
            userId,
            cancellationToken);

        if (notification is null)
        {
            throw new NotificationNotFoundException(notificationId);
        }

        if (notification.IsRead)
        {
            return;
        }

        notification.IsRead = true;
        notification.ReadAt = timeProvider.GetUtcNow();
        await notificationRepository.UpdateAsync(notification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Notification marked as read. NotificationId={NotificationId}, UserId={UserId}",
            notificationId,
            userId);
    }
}
