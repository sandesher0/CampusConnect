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
using Shouldly;
using Xunit;

public class GetCommunityPostsFacadeTests
{
    private readonly ICommunityRepository communityRepository = Substitute.For<ICommunityRepository>();
    private readonly ICommunityMemberRepository communityMemberRepository = Substitute.For<ICommunityMemberRepository>();
    private readonly ICommunityPostRepository communityPostRepository = Substitute.For<ICommunityPostRepository>();
    private readonly GetCommunityPostsFacade sut;

    public GetCommunityPostsFacadeTests()
    {
        sut = new GetCommunityPostsFacade(
            communityRepository,
            communityMemberRepository,
            communityPostRepository,
            NullLogger<GetCommunityPostsFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenCommunityDoesNotExist_ThrowsCommunityNotFoundException()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        var page = new PageRequest { Page = 1, PageSize = 20 };
        communityRepository.GetByIdAsync(communityId, ct).Returns((CommunityEntity?)null);

        var ex = await Should.ThrowAsync<CommunityNotFoundException>(
            () => sut.HandleAsync(communityId, userId, page, ct));

        ex.Message.ShouldContain(communityId.ToString());
        await communityPostRepository.DidNotReceive()
            .GetByCommunityIdAsync(Arg.Any<Guid>(), Arg.Any<PageRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenUserIsNotMember_ThrowsForbiddenException()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        var page = new PageRequest { Page = 1, PageSize = 20 };
        communityRepository.GetByIdAsync(communityId, ct).Returns(CommunityTestData.CreateCommunityEntity(id: communityId));
        communityMemberRepository.GetByCommunityIdAndUserId(communityId, userId, ct).Returns((CommunityMember?)null);

        var ex = await Should.ThrowAsync<ForbiddenException>(
            () => sut.HandleAsync(communityId, userId, page, ct));

        ex.Message.ShouldContain("must be a member");
    }

    [Fact]
    public async Task HandleAsync_WhenUserIsMember_ReturnsMappedPagedPosts()
    {
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        var page = new PageRequest { Page = 1, PageSize = 20 };
        var post = CommunityTestData.CreateCommunityPostEntity(communityId: communityId, authorUserId: userId);

        communityRepository.GetByIdAsync(communityId, ct).Returns(CommunityTestData.CreateCommunityEntity(id: communityId));
        communityMemberRepository.GetByCommunityIdAndUserId(communityId, userId, ct)
            .Returns(CommunityTestData.CreateCommunityMember(
                communityId: communityId,
                userId: userId,
                memberType: MemberType.ClubMember));
        communityPostRepository.GetByCommunityIdAsync(communityId, page, ct)
            .Returns(new PagedResult<CommunityPostEntity>([post], 1, 1, 20));

        var result = await sut.HandleAsync(communityId, userId, page, ct);

        result.Items.Count.ShouldBe(1);
        var response = result.Items.Single();
        response.Id.ShouldBe(post.Id);
        response.CommunityId.ShouldBe(communityId);
        response.Content.ShouldBe(post.Content);
        response.CreatedAt.ShouldBe(post.CreatedAt);
        response.Author.UserId.ShouldBe(userId);
        response.Author.FirstName.ShouldBe("Alice");
        response.Author.LastName.ShouldBe("Smith");
        result.totalCount.ShouldBe(1);
        result.TotalPages.ShouldBe(1);
    }
}
