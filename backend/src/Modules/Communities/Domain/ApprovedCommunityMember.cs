namespace Modules.Communities.Domain;

public sealed record ApprovedCommunityMember(
    Guid RequesterUserId,
    Guid CommunityId,
    string CommunityName);
