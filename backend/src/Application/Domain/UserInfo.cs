
namespace Application.Domain;

public class UserInfo
{
    public required Guid Id { get; set; }

    public required string Email { get; set; } = default!;

    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public string? PhoneNumber { get; set; }
    public string? ProfileImageUrl { get; set; }

    public string? Major { get; set; }
    public string? Bio { get; set; }
    public string[] Interests { get; set; } = [];
    public DateTimeOffset? OnboardingCompletedAt { get; set; }
}