using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Interfaces;

namespace Modules.Notifications.Ports;

public interface INotificationPreferenceRepository : IBaseRepository<NotificationPreferenceEntity>
{
    Task<IReadOnlyList<NotificationPreferenceEntity>> GetByUserAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationPreferenceEntity>> GetByUsersAndTypesAsync(
        IReadOnlyCollection<Guid> userIds,
        IReadOnlyCollection<NotificationType> types,
        CancellationToken cancellationToken);
}
