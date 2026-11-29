using SharedKernel.Constants;

namespace Modules.Notifications.Domain;

public sealed record NotificationDraft(
    Guid RecipientUserId,
    NotificationType Type,
    Guid? ActorUserId,
    Guid? CommunityId,
    Guid? EventId,
    string Title,
    string Message,
    string? DedupeKey = null);
