namespace SharedKernel.Constants;

public sealed record NotificationTypeDefault(bool EnabledByDefault, bool CanDisable);

public static class NotificationTypeDefaults
{
    private static readonly IReadOnlyDictionary<NotificationType, NotificationTypeDefault> Defaults =
        new Dictionary<NotificationType, NotificationTypeDefault>
        {
            [NotificationType.CommunityJoinRequested] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.CommunityMemberApproved] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.CommunityMemberJoined] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.CommunityMemberLimitReached] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.NewCommunityEvent] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.EventReservationReceived] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.EventReservationCancelled] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.EventCapacityReached] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.EventStartingSoon] = new(EnabledByDefault: true, CanDisable: true),
            [NotificationType.PasswordChanged] = new(EnabledByDefault: true, CanDisable: false)
        };

    public static IReadOnlyCollection<NotificationType> AllTypes { get; } =
        Enum.GetValues<NotificationType>();

    public static NotificationTypeDefault Get(NotificationType type)
    {
        if (!Defaults.TryGetValue(type, out var value))
        {
            throw new InvalidOperationException($"No notification defaults registered for type '{type}'.");
        }

        return value;
    }

    public static bool IsEnabledByDefault(NotificationType type) => Get(type).EnabledByDefault;

    public static bool CanDisable(NotificationType type) => Get(type).CanDisable;

    public static bool AllowsSelfNotification(NotificationType type) => type == NotificationType.PasswordChanged;
}
