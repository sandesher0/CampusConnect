// Ref: workflow.md §0 AI Development Guidelines | Feature: TestData
namespace Modules.Notifications.Tests.TestData;

using Modules.Notifications.Domain;
using SharedKernel.Constants;
using SharedKernel.Entities;

public static class NotificationTestData
{
    public static readonly Guid DefaultUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid DefaultActorUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DefaultCommunityId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid DefaultEventId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid DefaultNotificationId = Guid.Parse("55555555-5555-5555-5555-555555555555");

    public static readonly DateTimeOffset DefaultNow = DateTimeOffset.Parse("2026-11-29T10:00:00Z");

    public static NotificationDraft CreateDraft(
        Guid? recipientUserId = null,
        NotificationType type = NotificationType.CommunityMemberJoined,
        Guid? actorUserId = null,
        Guid? communityId = null,
        Guid? eventId = null,
        string? dedupeKey = null) =>
        new(
            RecipientUserId: recipientUserId ?? DefaultUserId,
            Type: type,
            ActorUserId: actorUserId ?? DefaultActorUserId,
            CommunityId: communityId ?? DefaultCommunityId,
            EventId: eventId,
            Title: "Title",
            Message: "Message",
            DedupeKey: dedupeKey);

    public static NotificationEntity CreateNotificationEntity(
        Guid? id = null,
        Guid? recipientUserId = null,
        NotificationType type = NotificationType.CommunityMemberJoined,
        bool isRead = false,
        string? dedupeKey = null,
        DateTimeOffset? createdAt = null) =>
        new()
        {
            Id = id ?? DefaultNotificationId,
            RecipientUserId = recipientUserId ?? DefaultUserId,
            Type = type,
            ActorUserId = DefaultActorUserId,
            CommunityId = DefaultCommunityId,
            EventId = null,
            Title = "Title",
            Message = "Message",
            IsRead = isRead,
            ReadAt = isRead ? DefaultNow : null,
            CreatedAt = createdAt ?? DefaultNow,
            DedupeKey = dedupeKey
        };

    public static NotificationPreferenceEntity CreatePreferenceEntity(
        NotificationType type = NotificationType.CommunityMemberJoined,
        bool isEnabled = true,
        Guid? userId = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId ?? DefaultUserId,
            Type = type,
            IsEnabled = isEnabled,
            UpdatedAt = DefaultNow
        };
}
