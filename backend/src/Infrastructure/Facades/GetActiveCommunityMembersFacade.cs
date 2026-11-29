using Microsoft.EntityFrameworkCore;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;

namespace Infrastructure.Facades;

public class GetActiveCommunityMembersFacade : IGetActiveCommunityMembersFacade
{
    private readonly AppDbContext context;

    public GetActiveCommunityMembersFacade(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<CommunityActiveMembers> HandleAsync(
        Guid communityId,
        CancellationToken cancellationToken)
    {
        var communityName = await context.Community
            .AsNoTracking()
            .Where(community => community.Id == communityId && community.DeletedAt == null)
            .Select(community => community.CommunityName)
            .SingleOrDefaultAsync(cancellationToken);

        if (communityName is null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        var userIds = await context.CommunityMember
            .AsNoTracking()
            .Where(member =>
                member.CommunityId == communityId &&
                member.DeletedAt == null &&
                member.Status == CommunityMemberStatus.Active)
            .Select(member => member.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        return new CommunityActiveMembers(communityName, userIds);
    }
}
