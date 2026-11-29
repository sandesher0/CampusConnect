namespace Modules.Notifications.Options;

public class NotificationOptions
{
    public const string SectionName = "Notifications";

    public TimeSpan EventReminderWindow { get; init; } = TimeSpan.FromHours(24);

    public TimeSpan RetentionPeriod { get; init; } = TimeSpan.FromDays(30);
}
