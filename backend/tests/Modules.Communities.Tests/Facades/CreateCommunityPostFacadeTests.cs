// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Communities.Facades
namespace Modules.Communities.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Modules.Communities.Domain;
using Modules.Communities.Facades;
using Modules.Communities.Ports;
using Modules.Communities.Tests.TestData;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using Shouldly;
using Xunit;

public class CreateCommunityPostFacadeTests
{
    private static readonly DateTimeOffset FixedNow = DateTimeOffset.Parse("2026-11-29T12:00:00Z");

    private readonly ICommunityRepository communityRepository = Substitute.For<ICommunityRepository>();
    private readonly ICommunityMemberRepository communityMemberRepository = Substitute.For<ICommunityMemberRepository>();
    private readonly ICommunityPostRepository communityPostRepository = Substitute.For<ICommunityPostRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CreateCommunityPostFacade sut;

    public CreateCommunityPostFacadeTests()
    {
        sut = new CreateCommunityPostFacade(
            communityRepository,
            communityMemberRepository,
            communityPostRepository,
            unitOfWork,
            new FixedTimeProvider(FixedNow),
            NullLogger<CreateCommunityPostFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenCommunityDoesNotExist_ThrowsCommunityNotFoundException()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        communityRepository.GetByIdAsync(communityId, ct).Returns((CommunityEntity?)null);

        var ex = await Should.ThrowAsync<CommunityNotFoundException>(
            () => sut.HandleAsync(communityId, userId, "Hello", ct));

        ex.Message.ShouldContain(communityId.ToString());
        await communityPostRepository.DidNotReceive()
            .AddAsync(Arg.Any<CommunityPostEntity>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenUserIsNotMember_ThrowsForbiddenException()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        communityRepository.GetByIdAsync(communityId, ct).Returns(CommunityTestData.CreateCommunityEntity(id: communityId));
        communityMemberRepository.GetByCommunityIdAndUserId(communityId, userId, ct).Returns((CommunityMember?)null);

        var ex = await Should.ThrowAsync<ForbiddenException>(
            () => sut.HandleAsync(communityId, userId, "Hello", ct));

        ex.Message.ShouldContain("must be a member");
    }

    [Fact]
    public async Task HandleAsync_WhenUserIsNotClubOfficer_ThrowsForbiddenException()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        communityRepository.GetByIdAsync(communityId, ct).Returns(CommunityTestData.CreateCommunityEntity(id: communityId));
        communityMemberRepository.GetByCommunityIdAndUserId(communityId, userId, ct)
            .Returns(CommunityTestData.CreateCommunityMember(
                communityId: communityId,
                userId: userId,
                memberType: MemberType.ClubMember));

        var ex = await Should.ThrowAsync<ForbiddenException>(
            () => sut.HandleAsync(communityId, userId, "Hello", ct));

        ex.Message.ShouldContain("Only club officers");
    }

    [Fact]
    public async Task HandleAsync_WhenUserIsClubOfficer_CreatesPost()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        communityRepository.GetByIdAsync(communityId, ct).Returns(CommunityTestData.CreateCommunityEntity(id: communityId));
        communityMemberRepository.GetByCommunityIdAndUserId(communityId, userId, ct)
            .Returns(CommunityTestData.CreateCommunityMember(
                communityId: communityId,
                userId: userId,
                memberType: MemberType.ClubOfficer));

        await sut.HandleAsync(communityId, userId, "  Hello world  ", ct);

        await communityPostRepository.Received(1).AddAsync(
            Arg.Is<CommunityPostEntity>(post =>
                post.CommunityId == communityId &&
                post.AuthorUserId == userId &&
                post.Content == "Hello world" &&
                post.CreatedAt == FixedNow),
            ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset now;

        public FixedTimeProvider(DateTimeOffset now)
        {
            this.now = now;
        }

        public override DateTimeOffset GetUtcNow() => now;
    }
}
