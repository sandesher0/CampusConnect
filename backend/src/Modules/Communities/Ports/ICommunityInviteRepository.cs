using Modules.Communities.Domain;
using SharedKernel.Entities;
using SharedKernel.Interfaces;

namespace Modules.Communities.Ports;

public interface ICommunityInviteRepository : IBaseRepository<CommunityInviteEntity>
{
    Task<CommunityInvite?> GetByTokenAsync(string token, CancellationToken cancellationToken);
}
