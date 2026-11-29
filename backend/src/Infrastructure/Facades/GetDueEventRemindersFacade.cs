using Microsoft.EntityFrameworkCore;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;

namespace Infrastructure.Facades;

public class GetDueEventRemindersFacade : IGetDueEventRemindersFacade
{
    private readonly AppDbContext context;

    public GetDueEventRemindersFacade(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<IReadOnlyList<DueEventReminder>> HandleAsync(
        Guid userId,
        DateTimeOffset now,
        TimeSpan window,
        CancellationToken cancellationToken)
    {
        var windowEnd = now.Add(window);

        return await (
                from reservation in context.EventReservation.AsNoTracking()
                join @event in context.Event.AsNoTracking() on reservation.EventId equals @event.Id
                where reservation.UserId == userId &&
                      reservation.DeletedAt == null &&
                      @event.DeletedAt == null &&
                      @event.EventDate > now &&
                      @event.EventDate <= windowEnd
                select new DueEventReminder(
                    @event.Id,
                    @event.CommunityId,
                    @event.Title,
                    @event.EventDate))
            .ToListAsync(cancellationToken);
    }
}
