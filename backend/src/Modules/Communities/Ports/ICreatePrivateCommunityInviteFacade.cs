using SharedKernel.Response;

namespace Modules.Communities.Ports;

public interface ICreatePrivateCommunityInviteFacade
{
    Task<PrivateCommunityInviteResponse> HandleAsync(Guid communityId, Guid userId, CancellationToken cancellationToken);
}
