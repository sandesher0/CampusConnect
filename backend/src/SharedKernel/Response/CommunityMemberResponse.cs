using SharedKernel.Constants;

namespace SharedKernel.Response;

public sealed record CommunityMemberResponse
{
    public required Guid MemberId { get; init; }
    public required Guid CommunityId { get; init; }
    public required Guid UserId { get; init; }
    public required MemberType MemberType { get; init; }
    public required CommunityMemberStatus Status { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ApprovedAt { get; init; }
    public Guid? ApprovedByUserId { get; init; }
    public DateTimeOffset? ModifiedAt { get; init; }
    public required CommunityUserResponse User { get; init; }
}
