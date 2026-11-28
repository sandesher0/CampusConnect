namespace SharedKernel.Exceptions;

public class CommunityMembershipRequiredException : ForbiddenException
{
    public CommunityMembershipRequiredException(Guid communityId)
        : base("You need to be a member of the community to join the event")
    {
        CommunityId = communityId;
    }

    public Guid CommunityId { get; }
}
