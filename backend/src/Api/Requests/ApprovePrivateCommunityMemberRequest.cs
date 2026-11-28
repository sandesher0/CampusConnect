namespace Api.Requests;

public class ApprovePrivateCommunityMemberRequest
{
    public required Guid CommunityId { get; init; }
    public required Guid MemberId { get; init; }
}
