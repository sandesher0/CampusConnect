namespace SharedKernel.Response;

public sealed record CommunityPostAuthorResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string? ProfileImageUrl);

public sealed record CommunityPostResponse
{
    public required Guid Id { get; init; }
    public required Guid CommunityId { get; init; }
    public required CommunityPostAuthorResponse Author { get; init; }
    public required string Content { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
