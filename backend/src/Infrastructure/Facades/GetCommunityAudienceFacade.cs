using Microsoft.EntityFrameworkCore;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;

namespace Infrastructure.Facades;

public class GetCommunityAudienceFacade : IGetCommunityAudienceFacade
{
    private readonly AppDbContext context;

    public GetCommunityAudienceFacade(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<CommunityNotificationAudience> HandleAsync(
        Guid communityId,
        CancellationToken cancellationToken)
    {
        var community = await context.Community
            .AsNoTracking()
            .Where(community => community.Id == communityId && community.DeletedAt == null)
            .Select(community => new
            {
                community.CommunityName,
                community.CreatedBy,
                community.MaximumMembers
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (community is null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        var officerUserIds = await context.CommunityMember
            .AsNoTracking()
            .Where(member =>
                member.CommunityId == communityId &&
                member.DeletedAt == null &&
                member.Status == CommunityMemberStatus.Active &&
                member.MemberType == MemberType.ClubOfficer)
            .Select(member => member.UserId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var activeMemberCount = await context.CommunityMember
            .AsNoTracking()
            .CountAsync(
                member =>
                    member.CommunityId == communityId &&
                    member.DeletedAt == null &&
                    member.Status == CommunityMemberStatus.Active,
                cancellationToken);

        return new CommunityNotificationAudience(
            community.CommunityName,
            community.CreatedBy,
            officerUserIds,
            community.MaximumMembers,
            activeMemberCount);
    }
}
