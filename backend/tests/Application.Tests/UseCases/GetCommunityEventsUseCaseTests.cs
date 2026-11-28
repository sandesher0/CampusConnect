namespace Application.Tests.UseCases;

using Application.Tests.TestData;
using Application.UseCase;
using Microsoft.Extensions.Logging.Abstractions;
using Modules.Auth.Ports;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using Modules.Events.Domain;
using Modules.Events.Ports;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using Shouldly;
using Xunit;

public class GetCommunityEventsUseCaseTests
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade = Substitute.For<IGetUserIdByAccountIdFacade>();
    private readonly ICommunityRepository communityRepository = Substitute.For<ICommunityRepository>();
    private readonly ICommunityMemberRepository communityMemberRepository = Substitute.For<ICommunityMemberRepository>();
    private readonly IEventRepository eventRepository = Substitute.For<IEventRepository>();
    private readonly GetCommunityEventsUseCase sut;

    public GetCommunityEventsUseCaseTests()
    {
        sut = new GetCommunityEventsUseCase(
            getUserIdByAccountIdFacade,
            communityRepository,
            communityMemberRepository,
            eventRepository,
            NullLogger<GetCommunityEventsUseCase>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenAccountNotFound_ThrowsAccountNotFoundException()
    {
        var ct = new CancellationToken();
        getUserIdByAccountIdFacade.HandleAsync(ApplicationTestData.DefaultAccountId, ct).Returns((Guid?)null);

        await Should.ThrowAsync<AccountNotFoundException>(() => sut.HandleAsync(
            ApplicationTestData.DefaultAccountId,
            ApplicationTestData.DefaultCommunityId,
            new PageRequest(),
            ct));
    }

    [Fact]
    public async Task HandleAsync_WhenCommunityNotFound_ThrowsCommunityNotFoundException()
    {
        var ct = new CancellationToken();
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var communityId = ApplicationTestData.DefaultCommunityId;

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        communityRepository.GetByIdAsync(communityId, ct).Returns((CommunityEntity?)null);

        await Should.ThrowAsync<CommunityNotFoundException>(() => sut.HandleAsync(
            accountId, communityId, new PageRequest(), ct));
    }

    [Fact]
    public async Task HandleAsync_WhenPrivateCommunityAndUserIsNotMember_ThrowsForbiddenException()
    {
        var ct = new CancellationToken();
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var communityId = ApplicationTestData.DefaultCommunityId;

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        communityRepository.GetByIdAsync(communityId, ct)
            .Returns(CreateCommunity(communityId, createdBy: Guid.NewGuid(), CommunityType.Private));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns((CommunityMember?)null);

        await Should.ThrowAsync<ForbiddenException>(() => sut.HandleAsync(
            accountId, communityId, new PageRequest(), ct));

        await eventRepository.DidNotReceive().GetByCommunityIdAsync(
            Arg.Any<Guid>(), Arg.Any<PageRequest>(), Arg.Any<bool>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenPrivateCommunityAndUserIsMember_ReturnsAllEvents()
    {
        var ct = new CancellationToken();
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var communityId = ApplicationTestData.DefaultCommunityId;

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        communityRepository.GetByIdAsync(communityId, ct)
            .Returns(CreateCommunity(communityId, createdBy: Guid.NewGuid(), CommunityType.Private));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns(CreateMember(communityId, userId));
        eventRepository.GetByCommunityIdAsync(communityId, Arg.Any<PageRequest>(), false, ct)
            .Returns(CreateEvents(communityId));

        var result = await sut.HandleAsync(accountId, communityId, new PageRequest(), ct);

        result.Items.Count.ShouldBe(1);
        result.Items[0].CommunityId.ShouldBe(communityId);
        await eventRepository.Received(1).GetByCommunityIdAsync(
            communityId, Arg.Any<PageRequest>(), false, ct);
    }

    [Fact]
    public async Task HandleAsync_WhenPublicCommunityAndUserIsNotMember_RequestsPublicEventsOnly()
    {
        var ct = new CancellationToken();
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var communityId = ApplicationTestData.DefaultCommunityId;

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        communityRepository.GetByIdAsync(communityId, ct)
            .Returns(CreateCommunity(communityId, createdBy: Guid.NewGuid(), CommunityType.Public));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns((CommunityMember?)null);
        eventRepository.GetByCommunityIdAsync(communityId, Arg.Any<PageRequest>(), true, ct)
            .Returns(CreateEvents(communityId));

        var result = await sut.HandleAsync(accountId, communityId, new PageRequest(), ct);

        result.Items.Count.ShouldBe(1);
        await eventRepository.Received(1).GetByCommunityIdAsync(
            communityId, Arg.Any<PageRequest>(), true, ct);
    }

    [Fact]
    public async Task HandleAsync_WhenPublicCommunityAndUserIsMember_ReturnsAllEvents()
    {
        var ct = new CancellationToken();
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var communityId = ApplicationTestData.DefaultCommunityId;

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        communityRepository.GetByIdAsync(communityId, ct)
            .Returns(CreateCommunity(communityId, createdBy: Guid.NewGuid(), CommunityType.Public));
        communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId, ct)
            .Returns(CreateMember(communityId, userId));
        eventRepository.GetByCommunityIdAsync(communityId, Arg.Any<PageRequest>(), false, ct)
            .Returns(CreateEvents(communityId));

        var result = await sut.HandleAsync(accountId, communityId, new PageRequest(), ct);

        result.Items.Count.ShouldBe(1);
        await eventRepository.Received(1).GetByCommunityIdAsync(
            communityId, Arg.Any<PageRequest>(), false, ct);
    }

    private static CommunityEntity CreateCommunity(Guid communityId, Guid createdBy, CommunityType type) =>
        new()
        {
            Id = communityId,
            CommunityName = "Community",
            MaximumMembers = 100,
            CommunityType = type,
            CreatedBy = createdBy,
            Status = CommunityStatusType.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };

    private static CommunityMember CreateMember(Guid communityId, Guid userId) =>
        new()
        {
            CommunityId = communityId,
            UserId = userId,
            MemberType = MemberType.ClubMember,
            Status = CommunityMemberStatus.Active
        };

    private static PagedResult<Event> CreateEvents(Guid communityId) =>
        new(
            new List<Event>
            {
                new()
                {
                    Id = ApplicationTestData.DefaultEventId,
                    Title = "Event",
                    Description = "Desc",
                    Location = "Loc",
                    CommunityId = communityId,
                    CreatedBy = ApplicationTestData.DefaultUserId,
                    Capacity = 10,
                    EventDate = DateTimeOffset.UtcNow,
                    EventEndDate = DateTimeOffset.UtcNow.AddHours(2),
                    Visibility = EventVisibility.Private,
                    Category = EventCategory.Academic
                }
            },
            1,
            1,
            6);
}
