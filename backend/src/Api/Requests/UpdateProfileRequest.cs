namespace Api.Requests;

public class UpdateProfileRequest
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Major { get; set; }
    public string? Bio { get; set; }
    public string[]? Interests { get; set; }
    public bool? CompleteOnboarding { get; set; }
}
