using Modules.Notifications.Mappers.ToResponse;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Response;

namespace Modules.Notifications.Facades;

public class GetNotificationPageFacade : IGetNotificationPageFacade
{
    private readonly INotificationRepository notificationRepository;

    public GetNotificationPageFacade(INotificationRepository notificationRepository)
    {
        this.notificationRepository = notificationRepository;
    }

    public async Task<PagedResult<NotificationResponse>> HandleAsync(
        Guid userId,
        bool unreadOnly,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var pagedNotifications = await notificationRepository.GetByRecipientAsync(
            userId,
            unreadOnly,
            page,
            cancellationToken);

        return pagedNotifications.Map(NotificationEntityToResponse.ToResponse);
    }
}
