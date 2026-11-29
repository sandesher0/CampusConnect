using Infrastructure.Mapper.ToDomain;
using Microsoft.EntityFrameworkCore;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;

namespace Infrastructure.Repositories;

public class CommunityPostRepository : BaseRepository<AppDbContext, CommunityPostEntity>, ICommunityPostRepository
{
    public CommunityPostRepository(AppDbContext context) : base(context)
    {
    }

    public Task<PagedResult<CommunityPostEntity>> GetByCommunityIdAsync(
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        return dbSet
            .AsNoTracking()
            .Where(post => post.CommunityId == communityId)
            .Include(post => post.AuthorUser)
            .OrderByDescending(post => post.CreatedAt)
            .ThenByDescending(post => post.Id)
            .ToPagedAsync(page, cancellationToken);
    }
}
