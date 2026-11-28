namespace Modules.Communities.Ports;

public interface IApprovePrivateCommunityMemberFacade
{
    Task HandleAsync(Guid communityId, Guid approverUserId, Guid memberId, CancellationToken cancellationToken);
}
