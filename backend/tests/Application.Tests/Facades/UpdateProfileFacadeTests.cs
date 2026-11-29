// Ref: workflow.md §0 AI Development Guidelines | Feature: Application.Facades
namespace Application.Tests.Facades;

using Application.Facades;
using Application.Tests.TestData;
using Microsoft.Extensions.Logging.Abstractions;
using Modules.Users.Domain;
using Modules.Users.Ports;
using NSubstitute;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using Shouldly;
using Xunit;

public class UpdateProfileFacadeTests
{
    private static readonly DateTimeOffset FixedNow = DateTimeOffset.Parse("2026-11-29T12:00:00Z");

    private readonly IUserProfileRepository userProfileRepository = Substitute.For<IUserProfileRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly UpdateProfileFacade sut;

    public UpdateProfileFacadeTests()
    {
        sut = new UpdateProfileFacade(
            userProfileRepository,
            unitOfWork,
            new FixedTimeProvider(FixedNow),
            NullLogger<UpdateProfileFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenAccountNotFound_ThrowsAndDoesNotPersist()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var ct = new CancellationToken();
        userProfileRepository.GetByAccountIdAsync(accountId, ct).Returns((UserEntity?)null);

        var ex = await Should.ThrowAsync<AccountNotFoundException>(
            () => sut.HandleAsync(accountId, CreateProfile(), ct));

        ex.Message.ShouldContain(accountId.ToString());
        await userProfileRepository.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
        await unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task HandleAsync_WhenAccountExists_UpdatesNormalizedProfileAndPersists()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var ct = new CancellationToken();
        var user = CreateUserEntity();
        userProfileRepository.GetByAccountIdAsync(accountId, ct).Returns(user);

        await sut.HandleAsync(accountId, CreateProfile(), ct);

        user.FirstName.ShouldBe("Alex");
        user.LastName.ShouldBe("Rivera");
        user.Major.ShouldBe("Computer Science");
        user.Bio.ShouldBe("Campus event enthusiast.");
        user.Interests.ShouldBe(["Robotics", "AI"]);
        user.UpdatedAt.ShouldBe(FixedNow);

        await userProfileRepository.Received(1).UpdateAsync(user, ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task HandleAsync_WhenOptionalFieldsBlank_StoresNull()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var ct = new CancellationToken();
        var user = CreateUserEntity();
        userProfileRepository.GetByAccountIdAsync(accountId, ct).Returns(user);

        await sut.HandleAsync(
            accountId,
            new UpdateProfile
            {
                FirstName = "  Alex ",
                LastName = " Rivera  ",
                Major = "   ",
                Bio = null,
                Interests = ["  AI  ", "", "  "]
            },
            ct);

        user.FirstName.ShouldBe("Alex");
        user.LastName.ShouldBe("Rivera");
        user.Major.ShouldBeNull();
        user.Bio.ShouldBeNull();
        user.Interests.ShouldBe(["AI"]);
    }

    [Fact]
    public async Task HandleAsync_WhenInterestsOmitted_LeavesExistingInterestsUnchanged()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var ct = new CancellationToken();
        var user = CreateUserEntity();
        user.Interests = ["Existing"];
        userProfileRepository.GetByAccountIdAsync(accountId, ct).Returns(user);

        await sut.HandleAsync(
            accountId,
            new UpdateProfile
            {
                FirstName = "Alex",
                LastName = "Rivera",
                Interests = null
            },
            ct);

        user.Interests.ShouldBe(["Existing"]);
    }

    [Fact]
    public async Task HandleAsync_WhenCompleteOnboardingRequested_SetsCompletionTimestamp()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var ct = new CancellationToken();
        var user = CreateUserEntity();
        userProfileRepository.GetByAccountIdAsync(accountId, ct).Returns(user);

        var profile = CreateProfile();
        profile.CompleteOnboarding = true;
        await sut.HandleAsync(accountId, profile, ct);

        user.OnboardingCompletedAt.ShouldBe(FixedNow);
    }

    [Fact]
    public async Task HandleAsync_WhenCompletionAlreadyRecorded_DoesNotOverwriteTimestamp()
    {
        var accountId = ApplicationTestData.DefaultAccountId;
        var ct = new CancellationToken();
        var originalCompletion = DateTimeOffset.Parse("2026-01-02T00:00:00Z");
        var user = CreateUserEntity();
        user.OnboardingCompletedAt = originalCompletion;
        userProfileRepository.GetByAccountIdAsync(accountId, ct).Returns(user);

        var profile = CreateProfile();
        profile.CompleteOnboarding = true;
        await sut.HandleAsync(accountId, profile, ct);

        user.OnboardingCompletedAt.ShouldBe(originalCompletion);
    }

    private static UpdateProfile CreateProfile() =>
        new()
        {
            FirstName = " Alex ",
            LastName = " Rivera  ",
            Major = " Computer Science ",
            Bio = " Campus event enthusiast. ",
            Interests = ["Robotics", "AI", "Robotics"]
        };

    private static UserEntity CreateUserEntity() =>
        new()
        {
            Id = ApplicationTestData.DefaultUserId,
            Email = "alex@campus.edu",
            FirstName = "Old",
            LastName = "Name",
            CreatedAt = DateTimeOffset.Parse("2026-01-01T00:00:00Z")
        };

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
