namespace Modules.Notifications.Domain;

public sealed record CommunityActiveMembers(
    string CommunityName,
    IReadOnlyList<Guid> UserIds);
