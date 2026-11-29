using System.ComponentModel.DataAnnotations;

namespace SharedKernel.Entities;

public class UserEntity
{
    [Key]
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }

    public string? Major { get; set; }
    public string? Bio { get; set; }
    public string[] Interests { get; set; } = [];
    public DateTimeOffset? OnboardingCompletedAt { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }

    public virtual ICollection<UserPlanEntity> UserPlans { get; set; } = new List<UserPlanEntity>();
}
