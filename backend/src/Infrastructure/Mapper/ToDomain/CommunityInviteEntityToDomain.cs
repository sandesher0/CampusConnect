using Modules.Communities.Domain;
using SharedKernel.Entities;

namespace Infrastructure.Mapper.ToDomain;

public static class CommunityInviteEntityToDomain
{
    public static CommunityInvite ToDomain(CommunityInviteEntity entity)
    {
        return new CommunityInvite
        {
            Id = entity.Id,
            CommunityId = entity.CommunityId,
            CreatedBy = entity.CreatedBy,
            Token = entity.Token,
            ExpiresAt = entity.ExpiresAt,
            CreatedAt = entity.CreatedAt,
            UsedAt = entity.UsedAt,
            UsedByUserId = entity.UsedByUserId,
            UsedByMemberId = entity.UsedByMemberId
        };
    }
}
