using Infrastructure.Mapper.ToDomain;
using Microsoft.EntityFrameworkCore;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;

namespace Infrastructure.Repositories;

public class CommunityMemberRepository : BaseRepository<AppDbContext, CommunityMemberEntity>, ICommunityMemberRepository
{
    public CommunityMemberRepository(AppDbContext context) : base(context)
    {

    }

    public async Task<CommunityMember?> GetByCommunityIdAndUserId(Guid communityId, Guid userId, CancellationToken cancellationToken)
    {
        var communityMember = await dbSet
            .AsNoTracking()
            .Where(cm =>
                cm.CommunityId == communityId &&
                cm.UserId == userId &&
                cm.Status == CommunityMemberStatus.Active &&
                cm.DeletedAt == null)
            .FirstOrDefaultAsync(cancellationToken);

        if (communityMember is null)
        {
            return null;
        }

        return CommunityMemberToDomain.ToDomain(communityMember);
    }

    public async Task<CommunityMember?> GetAnyByCommunityIdAndUserIdAsync(Guid communityId, Guid userId, CancellationToken cancellationToken)
    {
        var communityMember = await dbSet
            .AsNoTracking()
            .Where(cm =>
                cm.CommunityId == communityId &&
                cm.UserId == userId &&
                cm.DeletedAt == null)
            .FirstOrDefaultAsync(cancellationToken);

        return communityMember is null ? null : CommunityMemberToDomain.ToDomain(communityMember);
    }

    public  Task<PagedResult<CommunityMemberEntity>> GetByCommunityIdAsync(
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        return dbSet
            .AsNoTracking()
            .Where(x =>
                x.CommunityId == communityId &&
                x.DeletedAt == null)
            .Include(x => x.User)
            .OrderBy(x => x.CreatedAt).ThenBy(x => x.Id)
            .ToPagedAsync(page, cancellationToken);
    }

    public Task<int> CountByCommunityIdAsync(Guid communityId, CancellationToken cancellationToken)
    {
        return dbSet
            .AsNoTracking()
            .Where(x =>
                x.CommunityId == communityId &&
                x.DeletedAt == null &&
                x.Status == CommunityMemberStatus.Active)
            .CountAsync(cancellationToken);
    }

}
