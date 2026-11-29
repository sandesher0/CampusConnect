using Modules.Notifications.Ports;

namespace Modules.Notifications.Facades;

public class GetUnreadNotificationCountFacade : IGetUnreadNotificationCountFacade
{
    private readonly INotificationRepository notificationRepository;

    public GetUnreadNotificationCountFacade(INotificationRepository notificationRepository)
    {
        this.notificationRepository = notificationRepository;
    }

    public Task<int> HandleAsync(Guid userId, CancellationToken cancellationToken)
    {
        return notificationRepository.CountUnreadAsync(userId, cancellationToken);
    }
}
