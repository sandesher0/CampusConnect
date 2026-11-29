using Microsoft.EntityFrameworkCore;
using Modules.Users.Ports;
using SharedKernel.Entities;

namespace Infrastructure.Repositories;

public class UserProfileRepository : BaseRepository<AppDbContext, UserEntity>, IUserProfileRepository
{
    private readonly AppDbContext dbContext;

    public UserProfileRepository(AppDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<UserEntity?> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return await dbContext.Account
            .AsNoTracking()
            .Where(account => account.Id == accountId)
            .Select(account => account.User)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
