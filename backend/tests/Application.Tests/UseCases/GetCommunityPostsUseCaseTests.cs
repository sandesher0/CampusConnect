namespace Application.Tests.UseCases;

using Application.Tests.TestData;
using Application.UseCase;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;
using Shouldly;
using Xunit;

public class GetCommunityPostsUseCaseTests
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade = Substitute.For<IGetUserIdByAccountIdFacade>();
    private readonly IGetCommunityPostsFacade getCommunityPostsFacade = Substitute.For<IGetCommunityPostsFacade>();
    private readonly GetCommunityPostsUseCase sut;

    public GetCommunityPostsUseCaseTests()
    {
        sut = new GetCommunityPostsUseCase(getUserIdByAccountIdFacade, getCommunityPostsFacade);
    }

    [Fact]
    public async Task HandleAsync_WhenAccountNotFound_ThrowsAccountNotFoundException()
    {
        var ct = new CancellationToken();
        getUserIdByAccountIdFacade
            .HandleAsync(ApplicationTestData.DefaultAccountId, ct)
            .Returns((Guid?)null);

        await Should.ThrowAsync<AccountNotFoundException>(() => sut.HandleAsync(
            ApplicationTestData.DefaultAccountId,
            ApplicationTestData.DefaultCommunityId,
            new PageRequest(),
            ct));

        await getCommunityPostsFacade.DidNotReceive().HandleAsync(
            Arg.Any<Guid>(),
            Arg.Any<Guid>(),
            Arg.Any<PageRequest>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenAccountFound_ReturnsFacadeResult()
    {
        var ct = new CancellationToken();
        var page = new PageRequest { Page = 1, PageSize = 20 };
        var expected = new PagedResult<CommunityPostResponse>(
            [
                new CommunityPostResponse
                {
                    Id = Guid.CreateVersion7(),
                    CommunityId = ApplicationTestData.DefaultCommunityId,
                    Author = new CommunityPostAuthorResponse(
                        ApplicationTestData.DefaultUserId,
                        "Alice",
                        "Smith",
                        null),
                    Content = "Hello",
                    CreatedAt = DateTimeOffset.UtcNow
                }
            ],
            1,
            1,
            20);

        getUserIdByAccountIdFacade
            .HandleAsync(ApplicationTestData.DefaultAccountId, ct)
            .Returns(ApplicationTestData.DefaultUserId);
        getCommunityPostsFacade
            .HandleAsync(ApplicationTestData.DefaultCommunityId, ApplicationTestData.DefaultUserId, page, ct)
            .Returns(expected);

        var result = await sut.HandleAsync(
            ApplicationTestData.DefaultAccountId,
            ApplicationTestData.DefaultCommunityId,
            page,
            ct);

        result.ShouldBe(expected);
        await getCommunityPostsFacade.Received(1).HandleAsync(
            ApplicationTestData.DefaultCommunityId,
            ApplicationTestData.DefaultUserId,
            page,
            ct);
    }
}
