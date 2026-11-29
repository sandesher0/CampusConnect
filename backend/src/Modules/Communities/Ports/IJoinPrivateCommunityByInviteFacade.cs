using Modules.Communities.Domain;

namespace Modules.Communities.Ports;

public interface IJoinPrivateCommunityByInviteFacade
{
    Task<CommunityInviteJoinResult> HandleAsync(
        string inviteToken,
        Guid userId,
        CancellationToken cancellationToken);
}
