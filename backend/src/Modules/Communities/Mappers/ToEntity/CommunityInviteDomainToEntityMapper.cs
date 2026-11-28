using Modules.Communities.Domain;
using SharedKernel.Entities;

namespace Modules.Communities.Mapper.ToEntities;

public static class CommunityInviteDomainToEntityMapper
{
    public static CommunityInviteEntity ToEntity(CommunityInvite domain)
    {
        return new CommunityInviteEntity
        {
            Id = domain.Id == Guid.Empty ? Guid.CreateVersion7() : domain.Id,
            CommunityId = domain.CommunityId,
            CreatedBy = domain.CreatedBy,
            Token = domain.Token,
            ExpiresAt = domain.ExpiresAt,
            CreatedAt = domain.CreatedAt,
            UsedAt = domain.UsedAt,
            UsedByUserId = domain.UsedByUserId,
            UsedByMemberId = domain.UsedByMemberId
        };
    }
}
