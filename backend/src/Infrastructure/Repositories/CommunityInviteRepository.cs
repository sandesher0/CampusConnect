using Infrastructure.Mapper.ToDomain;
using Microsoft.EntityFrameworkCore;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using SharedKernel.Entities;

namespace Infrastructure.Repositories;

public class CommunityInviteRepository : BaseRepository<AppDbContext, CommunityInviteEntity>, ICommunityInviteRepository
{
    public CommunityInviteRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<CommunityInvite?> GetByTokenAsync(string token, CancellationToken cancellationToken)
    {
        var entity = await dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Token == token && x.DeletedAt == null, cancellationToken);

        return entity is null ? null : CommunityInviteEntityToDomain.ToDomain(entity);
    }
}
