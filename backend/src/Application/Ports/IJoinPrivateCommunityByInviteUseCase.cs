namespace Application.Ports;

public interface IJoinPrivateCommunityByInviteUseCase
{
    Task HandleAsync(Guid accountId, string inviteToken, CancellationToken cancellationToken);
}
