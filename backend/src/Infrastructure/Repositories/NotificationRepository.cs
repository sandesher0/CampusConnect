using Microsoft.EntityFrameworkCore;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;

namespace Infrastructure.Repositories;

public class NotificationRepository
    : BaseRepository<AppDbContext, NotificationEntity>, INotificationRepository
{
    public NotificationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<NotificationEntity>> GetByRecipientAsync(
        Guid userId,
        bool unreadOnly,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var query = dbSet
            .AsNoTracking()
            .Where(notification => notification.RecipientUserId == userId);

        if (unreadOnly)
        {
            query = query.Where(notification => !notification.IsRead);
        }

        return await query
            .OrderByDescending(notification => notification.CreatedAt)
            .ThenByDescending(notification => notification.Id)
            .ToPagedAsync(page, cancellationToken);
    }

    public Task<int> CountUnreadAsync(Guid userId, CancellationToken cancellationToken)
    {
        return dbSet
            .AsNoTracking()
            .CountAsync(
                notification => notification.RecipientUserId == userId && !notification.IsRead,
                cancellationToken);
    }

    public Task<NotificationEntity?> GetByIdForRecipientAsync(
        Guid notificationId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbSet
            .FirstOrDefaultAsync(
                notification => notification.Id == notificationId &&
                                notification.RecipientUserId == userId,
                cancellationToken);
    }

    public Task<int> MarkAllReadAsync(
        Guid userId,
        DateTimeOffset readAt,
        CancellationToken cancellationToken)
    {
        return dbSet
            .Where(notification => notification.RecipientUserId == userId && !notification.IsRead)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(notification => notification.IsRead, true)
                    .SetProperty(notification => notification.ReadAt, readAt),
                cancellationToken);
    }

    public Task<int> DeleteOldAsync(
        Guid userId,
        DateTimeOffset cutoff,
        CancellationToken cancellationToken)
    {
        return dbSet
            .Where(notification => notification.RecipientUserId == userId &&
                                   notification.CreatedAt < cutoff)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<NotificationEntity> notifications,
        CancellationToken cancellationToken)
    {
        await dbSet.AddRangeAsync(notifications, cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationDedupeKey>> GetExistingDedupeKeysAsync(
        IReadOnlyCollection<Guid> recipientUserIds,
        IReadOnlyCollection<string> dedupeKeys,
        CancellationToken cancellationToken)
    {
        var existing = await dbSet
            .AsNoTracking()
            .Where(notification =>
                recipientUserIds.Contains(notification.RecipientUserId) &&
                notification.DedupeKey != null &&
                dedupeKeys.Contains(notification.DedupeKey))
            .Select(notification => new NotificationDedupeKey(
                notification.RecipientUserId,
                notification.DedupeKey!))
            .ToListAsync(cancellationToken);

        return existing;
    }
}
