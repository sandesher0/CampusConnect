namespace Modules.Communities.Ports;

public interface IJoinPrivateCommunityByInviteFacade
{
    Task HandleAsync(string inviteToken, Guid userId, CancellationToken cancellationToken);
}
