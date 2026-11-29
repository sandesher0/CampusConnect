using Microsoft.EntityFrameworkCore;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;

namespace Infrastructure.Repositories;

public class NotificationPreferenceRepository
    : BaseRepository<AppDbContext, NotificationPreferenceEntity>, INotificationPreferenceRepository
{
    public NotificationPreferenceRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<NotificationPreferenceEntity>> GetByUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbSet
            .AsNoTracking()
            .Where(preference => preference.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationPreferenceEntity>> GetByUsersAndTypesAsync(
        IReadOnlyCollection<Guid> userIds,
        IReadOnlyCollection<NotificationType> types,
        CancellationToken cancellationToken)
    {
        var preferences = await dbSet
            .AsNoTracking()
            .Where(preference => userIds.Contains(preference.UserId))
            .ToListAsync(cancellationToken);

        return preferences
            .Where(preference => types.Contains(preference.Type))
            .ToList();
    }
}
