namespace Application.Tests.UseCases;

using Application.Ports;
using Application.Tests.TestData;
using Application.UseCase;
using Microsoft.Extensions.Logging.Abstractions;
using Modules.Auth.Ports;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;
using Shouldly;
using Xunit;

public class GetEventDetailsUseCaseTests
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade = Substitute.For<IGetUserIdByAccountIdFacade>();
    private readonly Modules.Events.Ports.IGetEventFacade getEventFacade = Substitute.For<Modules.Events.Ports.IGetEventFacade>();
    private readonly ICommunityMemberRepository communityMemberRepository = Substitute.For<ICommunityMemberRepository>();
    private readonly IGetEventDetailsUseCase sut;

    public GetEventDetailsUseCaseTests()
    {
        sut = new GetEventDetailsUseCase(
            getUserIdByAccountIdFacade,
            getEventFacade,
            communityMemberRepository,
            NullLogger<GetEventDetailsUseCase>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenUserIsNotMemberOfPublicCommunity_SetsJoinCommunityFlags()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var eventId = ApplicationTestData.DefaultEventId;
        var communityId = ApplicationTestData.DefaultCommunityId;
        var ct = new CancellationToken();

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        getEventFacade.HandleAsync(eventId, ct).Returns(new EventDetailResponse
        {
            Id = eventId,
            CommunityId = communityId,
            Title = "Event",
            Description = "Desc",
            Location = "Loc",
            CreatedBy = userId,
            Capacity = 10,
            ReservedCount = 0,
            EventDate = DateTimeOffset.UtcNow,
            EventEndDate = DateTimeOffset.UtcNow.AddHours(2),
            Visibility = EventVisibility.Public,
            Category = EventCategory.Academic,
            Organizer = new EventOrganizerUserResponse { Id = userId, Email = "test@campus.edu", FirstName = "A", LastName = "B" },
            OrganizerCommunity = new EventOrganizerCommunityResponse { CommunityId = communityId, CommunityName = "Comm", CommunityType = CommunityType.Public },
            CurrentUserIsCommunityMember = false,
            CurrentUserHasPendingCommunityJoinRequest = false,
            CanCurrentUserJoinCommunityDirectly = false,
            CommunityJoinRequirementMessage = null
        });
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct).Returns((Modules.Communities.Domain.CommunityMember?)null);

        var result = await sut.HandleAsync(accountId, eventId, ct);

        result.CurrentUserIsCommunityMember.ShouldBeFalse();
        result.CanCurrentUserJoinCommunityDirectly.ShouldBeTrue();
        result.CommunityJoinRequirementMessage.ShouldContain("join the community");
    }

    [Fact]
    public async Task HandleAsync_WhenAccountNotFound_ThrowsAccountNotFoundException()
    {
        var ct = new CancellationToken();
        getUserIdByAccountIdFacade.HandleAsync(ApplicationTestData.DefaultAccountId, ct).Returns((Guid?)null);

        await Should.ThrowAsync<AccountNotFoundException>(() => sut.HandleAsync(ApplicationTestData.DefaultAccountId, ApplicationTestData.DefaultEventId, ct));
    }

    [Fact]
    public async Task HandleAsync_WhenPrivateEventAndUserIsNotMember_ThrowsEventNotFoundException()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var eventId = ApplicationTestData.DefaultEventId;
        var communityId = ApplicationTestData.DefaultCommunityId;
        var ct = new CancellationToken();

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        getEventFacade.HandleAsync(eventId, ct).Returns(CreateEventResponse(
            eventId, communityId, EventVisibility.Private, createdBy: Guid.NewGuid()));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns((CommunityMember?)null);

        await Should.ThrowAsync<EventNotFoundException>(() => sut.HandleAsync(accountId, eventId, ct));
    }

    [Fact]
    public async Task HandleAsync_WhenPrivateEventAndUserIsActiveMember_ReturnsEvent()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var eventId = ApplicationTestData.DefaultEventId;
        var communityId = ApplicationTestData.DefaultCommunityId;
        var ct = new CancellationToken();

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        getEventFacade.HandleAsync(eventId, ct).Returns(CreateEventResponse(
            eventId, communityId, EventVisibility.Private, createdBy: Guid.NewGuid()));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns(new CommunityMember
            {
                CommunityId = communityId,
                UserId = userId,
                MemberType = MemberType.ClubMember,
                Status = CommunityMemberStatus.Active
            });

        var result = await sut.HandleAsync(accountId, eventId, ct);

        result.CurrentUserIsCommunityMember.ShouldBeTrue();
        result.Visibility.ShouldBe(EventVisibility.Private);
    }

    [Fact]
    public async Task HandleAsync_WhenPrivateEventAndUserIsCreator_ReturnsEvent()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var eventId = ApplicationTestData.DefaultEventId;
        var communityId = ApplicationTestData.DefaultCommunityId;
        var ct = new CancellationToken();

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        getEventFacade.HandleAsync(eventId, ct).Returns(CreateEventResponse(
            eventId, communityId, EventVisibility.Private, createdBy: userId));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns((CommunityMember?)null);

        var result = await sut.HandleAsync(accountId, eventId, ct);

        result.CurrentUserIsCommunityMember.ShouldBeFalse();
        result.CreatedBy.ShouldBe(userId);
    }

    private static EventDetailResponse CreateEventResponse(
        Guid eventId,
        Guid communityId,
        EventVisibility visibility,
        Guid createdBy) =>
        new()
        {
            Id = eventId,
            CommunityId = communityId,
            Title = "Event",
            Description = "Desc",
            Location = "Loc",
            CreatedBy = createdBy,
            Capacity = 10,
            ReservedCount = 0,
            EventDate = DateTimeOffset.UtcNow,
            EventEndDate = DateTimeOffset.UtcNow.AddHours(2),
            Visibility = visibility,
            Category = EventCategory.Academic,
            Organizer = new EventOrganizerUserResponse
            {
                Id = createdBy,
                Email = "test@campus.edu",
                FirstName = "A",
                LastName = "B"
            },
            OrganizerCommunity = new EventOrganizerCommunityResponse
            {
                CommunityId = communityId,
                CommunityName = "Comm",
                CommunityType = CommunityType.Private
            },
            CurrentUserIsCommunityMember = false,
            CurrentUserHasPendingCommunityJoinRequest = false,
            CanCurrentUserJoinCommunityDirectly = false,
            CommunityJoinRequirementMessage = null
        };
}
