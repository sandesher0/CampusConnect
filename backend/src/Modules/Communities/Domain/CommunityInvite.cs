namespace Modules.Communities.Domain;

public class CommunityInvite
{
    public Guid Id { get; set; }
    public required Guid CommunityId { get; set; }
    public required Guid CreatedBy { get; set; }
    public required string Token { get; set; }
    public required DateTimeOffset ExpiresAt { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public Guid? UsedByUserId { get; set; }
    public Guid? UsedByMemberId { get; set; }
}
