namespace Application.Ports;

public interface IApprovePrivateCommunityMemberUseCase
{
    Task HandleAsync(Guid accountId, Guid communityId, Guid memberId, CancellationToken cancellationToken);
}
