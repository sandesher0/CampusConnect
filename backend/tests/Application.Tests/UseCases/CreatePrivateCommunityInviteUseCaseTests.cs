namespace Application.Tests.UseCases;

using Application.Ports;
using Application.Tests.TestData;
using Application.UseCase;
using Microsoft.Extensions.Logging.Abstractions;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using NSubstitute;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using SharedKernel.Response;
using Shouldly;
using Xunit;

public class CreatePrivateCommunityInviteUseCaseTests
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade = Substitute.For<IGetUserIdByAccountIdFacade>();
    private readonly ICreatePrivateCommunityInviteFacade createPrivateCommunityInviteFacade = Substitute.For<ICreatePrivateCommunityInviteFacade>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICreatePrivateCommunityInviteUseCase sut;

    public CreatePrivateCommunityInviteUseCaseTests()
    {
        sut = new CreatePrivateCommunityInviteUseCase(
            getUserIdByAccountIdFacade,
            createPrivateCommunityInviteFacade,
            unitOfWork,
            NullLogger<CreatePrivateCommunityInviteUseCase>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenAccountNotFound_ThrowsAccountNotFoundException()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var communityId = ApplicationTestData.DefaultCommunityId;
        var ct = new CancellationToken();
        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns((Guid?)null);

        await Should.ThrowAsync<AccountNotFoundException>(() => sut.HandleAsync(accountId, communityId, ct));
        await createPrivateCommunityInviteFacade.DidNotReceive().HandleAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenAccountExists_CreatesInviteAndSaves()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var userId = ApplicationTestData.DefaultUserId;
        var communityId = ApplicationTestData.DefaultCommunityId;
        var ct = new CancellationToken();
        var response = new PrivateCommunityInviteResponse
        {
            CommunityId = communityId,
            InviteToken = "019b6d728f34430c9e2af6bc8b233c0f",
            InvitePath = "/join/community/private/019b6d728f34430c9e2af6bc8b233c0f",
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            ExpiresAt = DateTimeOffset.Parse("2026-01-08T00:00:00Z")
        };

        getUserIdByAccountIdFacade.HandleAsync(accountId, ct).Returns(userId);
        createPrivateCommunityInviteFacade.HandleAsync(communityId, userId, ct).Returns(response);

        var result = await sut.HandleAsync(accountId, communityId, ct);

        result.InviteToken.ShouldBe(response.InviteToken);
        await createPrivateCommunityInviteFacade.Received(1).HandleAsync(communityId, userId, ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }
}
