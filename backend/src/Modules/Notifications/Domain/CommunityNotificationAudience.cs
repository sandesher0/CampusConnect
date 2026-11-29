namespace Modules.Notifications.Domain;

public sealed record CommunityNotificationAudience(
    string CommunityName,
    Guid OwnerUserId,
    IReadOnlyList<Guid> OfficerUserIds,
    int MaximumMembers,
    int ActiveMemberCount);
