using Modules.Notifications.Domain;
using SharedKernel.Entities;

namespace Modules.Notifications.Mappers.ToEntity;

public static class NotificationDraftToEntity
{
    public static NotificationEntity ToEntity(NotificationDraft draft, DateTimeOffset createdAt)
    {
        return new NotificationEntity
        {
            Id = Guid.CreateVersion7(),
            RecipientUserId = draft.RecipientUserId,
            Type = draft.Type,
            ActorUserId = draft.ActorUserId,
            CommunityId = draft.CommunityId,
            EventId = draft.EventId,
            Title = draft.Title,
            Message = draft.Message,
            IsRead = false,
            ReadAt = null,
            CreatedAt = createdAt,
            DedupeKey = draft.DedupeKey
        };
    }
}
