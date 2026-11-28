using SharedKernel.Constants;

namespace SharedKernel.Response;

public sealed record EventDetailResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Location { get; init; }
    public required Guid CommunityId { get; init; }
    public required Guid CreatedBy { get; init; }
    public required int Capacity { get; init; }
    public required int ReservedCount { get; init; }
    public required DateTimeOffset EventDate { get; init; }
    public required DateTimeOffset EventEndDate { get; init; }
    public required EventVisibility Visibility { get; init; }
    public required EventCategory Category { get; init; }
    public required EventOrganizerUserResponse Organizer { get; init; }
    public required EventOrganizerCommunityResponse OrganizerCommunity { get; init; }
    public bool CurrentUserIsCommunityMember { get; init; }
    public bool CurrentUserHasPendingCommunityJoinRequest { get; init; }
    public bool CanCurrentUserJoinCommunityDirectly { get; init; }
    public string? CommunityJoinRequirementMessage { get; init; }
}
