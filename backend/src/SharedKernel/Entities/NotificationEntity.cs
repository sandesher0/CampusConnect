using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SharedKernel.Constants;

namespace SharedKernel.Entities;

public class NotificationEntity
{
    [Key]
    public required Guid Id { get; set; }

    public required Guid RecipientUserId { get; set; }

    public required NotificationType Type { get; set; }

    public Guid? ActorUserId { get; set; }

    public Guid? CommunityId { get; set; }

    public Guid? EventId { get; set; }

    public required string Title { get; set; }

    public required string Message { get; set; }

    public bool IsRead { get; set; }

    public DateTimeOffset? ReadAt { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }

    public string? DedupeKey { get; set; }

    [ForeignKey(nameof(RecipientUserId))]
    public virtual UserEntity RecipientUser { get; set; } = default!;

    [ForeignKey(nameof(ActorUserId))]
    public virtual UserEntity? ActorUser { get; set; }
}
