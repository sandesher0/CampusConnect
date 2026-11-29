using Microsoft.Extensions.Logging;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Modules.Notifications.Facades;

public class DeleteNotificationFacade : IDeleteNotificationFacade
{
    private readonly INotificationRepository notificationRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly ILogger<DeleteNotificationFacade> logger;

    public DeleteNotificationFacade(
        INotificationRepository notificationRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteNotificationFacade> logger)
    {
        this.notificationRepository = notificationRepository;
        this.unitOfWork = unitOfWork;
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

        await notificationRepository.DeleteAsync(notification, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Notification deleted. NotificationId={NotificationId}, UserId={UserId}",
            notificationId,
            userId);
    }
}
