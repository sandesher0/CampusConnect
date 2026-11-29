namespace Modules.Notifications.Domain;

public sealed record NotificationDedupeKey(Guid RecipientUserId, string DedupeKey);
