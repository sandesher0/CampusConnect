using SharedKernel.Constants;

namespace Modules.Communities.Domain;

public sealed record CommunityInviteJoinResult(
    Guid CommunityId,
    string CommunityName,
    Guid MemberId,
    CommunityMemberStatus Status);
