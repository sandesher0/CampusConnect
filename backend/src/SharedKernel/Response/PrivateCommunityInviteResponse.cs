namespace SharedKernel.Response;

public sealed record PrivateCommunityInviteResponse
{
    public required Guid CommunityId { get; init; }
    public required string InviteToken { get; init; }
    public required string InvitePath { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
}
