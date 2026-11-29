using SharedKernel.Entities;
using SharedKernel.Response;

namespace Modules.Notifications.Mappers.ToResponse;

public static class NotificationEntityToResponse
{
    public static NotificationResponse ToResponse(NotificationEntity entity)
    {
        return new NotificationResponse(
            entity.Id,
            entity.Type,
            entity.ActorUserId,
            entity.CommunityId,
            entity.EventId,
            entity.Title,
            entity.Message,
            entity.IsRead,
            entity.ReadAt,
            entity.CreatedAt);
    }
}
