using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SharedKernel.Constants;

namespace SharedKernel.Entities;

public class NotificationPreferenceEntity
{
    [Key]
    public required Guid Id { get; set; }

    public required Guid UserId { get; set; }

    public required NotificationType Type { get; set; }

    public required bool IsEnabled { get; set; }

    public required DateTimeOffset UpdatedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual UserEntity User { get; set; } = default!;
}
