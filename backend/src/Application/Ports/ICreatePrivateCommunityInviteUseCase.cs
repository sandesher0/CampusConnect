using SharedKernel.Response;

namespace Application.Ports;

public interface ICreatePrivateCommunityInviteUseCase
{
    Task<PrivateCommunityInviteResponse> HandleAsync(Guid accountId, Guid communityId, CancellationToken cancellationToken);
}
