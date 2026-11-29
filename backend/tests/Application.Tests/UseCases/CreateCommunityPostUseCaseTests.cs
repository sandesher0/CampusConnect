namespace Application.Tests.UseCases;

using Application.Tests.TestData;
using Application.UseCase;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using NSubstitute;
using SharedKernel.Exceptions;
using Shouldly;
using Xunit;

public class CreateCommunityPostUseCaseTests
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade = Substitute.For<IGetUserIdByAccountIdFacade>();
    private readonly ICreateCommunityPostFacade createCommunityPostFacade = Substitute.For<ICreateCommunityPostFacade>();
    private readonly CreateCommunityPostUseCase sut;

    public CreateCommunityPostUseCaseTests()
    {
        sut = new CreateCommunityPostUseCase(getUserIdByAccountIdFacade, createCommunityPostFacade);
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
            "Hello",
            ct));

        await createCommunityPostFacade.DidNotReceive().HandleAsync(
            Arg.Any<Guid>(),
            Arg.Any<Guid>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenAccountFound_DelegatesToFacadeWithUserId()
    {
        var ct = new CancellationToken();
        getUserIdByAccountIdFacade
            .HandleAsync(ApplicationTestData.DefaultAccountId, ct)
            .Returns(ApplicationTestData.DefaultUserId);

        await sut.HandleAsync(
            ApplicationTestData.DefaultAccountId,
            ApplicationTestData.DefaultCommunityId,
            "Hello",
            ct);

        await createCommunityPostFacade.Received(1).HandleAsync(
            ApplicationTestData.DefaultCommunityId,
            ApplicationTestData.DefaultUserId,
            "Hello",
            ct);
    }
}
