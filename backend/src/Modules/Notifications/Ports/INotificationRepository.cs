using Modules.Notifications.Domain;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Interfaces;

namespace Modules.Notifications.Ports;

public interface INotificationRepository : IBaseRepository<NotificationEntity>
{
    Task<PagedResult<NotificationEntity>> GetByRecipientAsync(
        Guid userId,
        bool unreadOnly,
        PageRequest page,
        CancellationToken cancellationToken);

    Task<int> CountUnreadAsync(Guid userId, CancellationToken cancellationToken);

    Task<NotificationEntity?> GetByIdForRecipientAsync(
        Guid notificationId,
        Guid userId,
        CancellationToken cancellationToken);

    Task<int> MarkAllReadAsync(
        Guid userId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken);

    Task<int> DeleteOldAsync(
        Guid userId,
        DateTimeOffset cutoff,
        CancellationToken cancellationToken);

    Task AddRangeAsync(
        IReadOnlyCollection<NotificationEntity> notifications,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationDedupeKey>> GetExistingDedupeKeysAsync(
        IReadOnlyCollection<Guid> recipientUserIds,
        IReadOnlyCollection<string> dedupeKeys,
        CancellationToken cancellationToken);
}
