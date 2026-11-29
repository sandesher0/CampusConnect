using SharedKernel.Entities;
using SharedKernel.Interfaces;

namespace Modules.Users.Ports;

public interface IUserProfileRepository : IBaseRepository<UserEntity>
{
    Task<UserEntity?> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
}
