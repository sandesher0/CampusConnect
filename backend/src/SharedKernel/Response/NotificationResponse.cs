using SharedKernel.Constants;

namespace SharedKernel.Response;

public sealed record NotificationResponse(
    Guid Id,
    NotificationType Type,
    Guid? ActorUserId,
    Guid? CommunityId,
    Guid? EventId,
    string Title,
    string Message,
    bool IsRead,
    DateTimeOffset? ReadAt,
    DateTimeOffset CreatedAt);
