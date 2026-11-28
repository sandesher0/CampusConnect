using SharedKernel.Constants;

namespace SharedKernel.Response;

public sealed record CommunityDetailResponse
{
    public required Guid CommunityId { get; init; }
    public required string CommunityName { get; init; }
    public required int MaximumMembers { get; init; }
    public required CommunityType CommunityType { get; init; }
    public required Guid CreatedBy { get; init; }
    public bool CurrentUserIsMember { get; init; }
    public bool CurrentUserHasPendingJoinRequest { get; init; }
    public bool CanCurrentUserJoinDirectly { get; init; }
    public bool RequiresInviteToJoin { get; init; }

    public required PagedResult<CommunityMemberResponse> CommunityMembers { get; init; }
}
