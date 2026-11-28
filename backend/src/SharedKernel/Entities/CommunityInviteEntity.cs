using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedKernel.Entities;

public class CommunityInviteEntity
{
    [Key]
    public required Guid Id { get; set; }
    public required Guid CommunityId { get; set; }
    public required Guid CreatedBy { get; set; }
    public required string Token { get; set; }
    public required DateTimeOffset ExpiresAt { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public Guid? UsedByUserId { get; set; }
    public Guid? UsedByMemberId { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    [ForeignKey(nameof(CommunityId))]
    public virtual CommunityEntity Community { get; set; } = default!;

    [ForeignKey(nameof(CreatedBy))]
    public virtual UserEntity CreatedByUser { get; set; } = default!;

    [ForeignKey(nameof(UsedByUserId))]
    public virtual UserEntity? UsedByUser { get; set; }

    [ForeignKey(nameof(UsedByMemberId))]
    public virtual CommunityMemberEntity? UsedByMember { get; set; }
}
