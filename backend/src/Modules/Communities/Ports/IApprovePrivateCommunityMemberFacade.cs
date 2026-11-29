using Modules.Communities.Domain;

namespace Modules.Communities.Ports;

public interface IApprovePrivateCommunityMemberFacade
{
    Task<ApprovedCommunityMember> HandleAsync(
        Guid communityId,
        Guid approverUserId,
        Guid memberId,
        CancellationToken cancellationToken);
}
