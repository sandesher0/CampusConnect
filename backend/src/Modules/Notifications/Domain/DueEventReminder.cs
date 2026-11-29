namespace Modules.Notifications.Domain;

public sealed record DueEventReminder(
    Guid EventId,
    Guid CommunityId,
    string Title,
    DateTimeOffset EventDate);
