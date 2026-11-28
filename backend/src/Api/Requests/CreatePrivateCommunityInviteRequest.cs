namespace Api.Requests;

public class CreatePrivateCommunityInviteRequest
{
    public required Guid CommunityId { get; init; }
}
