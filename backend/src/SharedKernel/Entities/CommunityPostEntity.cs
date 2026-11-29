using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedKernel.Entities;

public class CommunityPostEntity
{
    [Key]
    public required Guid Id { get; set; }
    public required Guid CommunityId { get; set; }
    public required Guid AuthorUserId { get; set; }
    public required string Content { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }

    [ForeignKey(nameof(CommunityId))]
    public virtual CommunityEntity Community { get; set; } = default!;

    [ForeignKey(nameof(AuthorUserId))]
    public virtual UserEntity AuthorUser { get; set; } = default!;
}
