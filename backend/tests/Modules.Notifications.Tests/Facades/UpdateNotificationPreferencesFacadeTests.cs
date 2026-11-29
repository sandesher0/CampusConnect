// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Modules.Notifications.Domain;
using Modules.Notifications.Facades;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using Shouldly;
using Xunit;

public class UpdateNotificationPreferencesFacadeTests
{
    private readonly INotificationPreferenceRepository preferenceRepository = Substitute.For<INotificationPreferenceRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly FixedTimeProvider timeProvider = new(NotificationTestData.DefaultNow);
    private readonly UpdateNotificationPreferencesFacade sut;

    public UpdateNotificationPreferencesFacadeTests()
    {
        preferenceRepository
            .GetByUserAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<NotificationPreferenceEntity>());

        sut = new UpdateNotificationPreferencesFacade(
            preferenceRepository,
            unitOfWork,
            timeProvider,
            NullLogger<UpdateNotificationPreferencesFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenDisablingNonDisableableType_ThrowsAndDoesNotPersist()
    {
        var ct = new CancellationToken();
        var updates = new[] { new NotificationPreferenceUpdate(NotificationType.PasswordChanged, false) };

        var ex = await Should.ThrowAsync<NotificationPreferenceNotAllowedException>(
            () => sut.HandleAsync(NotificationTestData.DefaultUserId, updates, ct));

        ex.NotificationType.ShouldBe(NotificationType.PasswordChanged);
        await preferenceRepository.DidNotReceive().AddAsync(
            Arg.Any<NotificationPreferenceEntity>(),
            Arg.Any<CancellationToken>());
        await preferenceRepository.DidNotReceive().UpdateAsync(
            Arg.Any<NotificationPreferenceEntity>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenPreferenceDoesNotExist_AddsPreferenceAndSaves()
    {
        var ct = new CancellationToken();
        var updates = new[] { new NotificationPreferenceUpdate(NotificationType.CommunityMemberJoined, false) };

        await sut.HandleAsync(NotificationTestData.DefaultUserId, updates, ct);

        await preferenceRepository.Received(1).AddAsync(
            Arg.Is<NotificationPreferenceEntity>(entity =>
                entity.UserId == NotificationTestData.DefaultUserId &&
                entity.Type == NotificationType.CommunityMemberJoined &&
                entity.IsEnabled == false &&
                entity.UpdatedAt == NotificationTestData.DefaultNow),
            ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task HandleAsync_WhenPreferenceChanges_UpdatesPreferenceAndSaves()
    {
        var ct = new CancellationToken();
        var existing = NotificationTestData.CreatePreferenceEntity(
            type: NotificationType.CommunityMemberJoined,
            isEnabled: true);
        preferenceRepository
            .GetByUserAsync(NotificationTestData.DefaultUserId, ct)
            .Returns(new[] { existing });
        var updates = new[] { new NotificationPreferenceUpdate(NotificationType.CommunityMemberJoined, false) };

        await sut.HandleAsync(NotificationTestData.DefaultUserId, updates, ct);

        existing.IsEnabled.ShouldBeFalse();
        existing.UpdatedAt.ShouldBe(NotificationTestData.DefaultNow);
        await preferenceRepository.Received(1).UpdateAsync(existing, ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task HandleAsync_WhenPreferenceUnchanged_DoesNotUpdateButSaves()
    {
        var ct = new CancellationToken();
        var existing = NotificationTestData.CreatePreferenceEntity(
            type: NotificationType.CommunityMemberJoined,
            isEnabled: true);
        preferenceRepository
            .GetByUserAsync(NotificationTestData.DefaultUserId, ct)
            .Returns(new[] { existing });
        var updates = new[] { new NotificationPreferenceUpdate(NotificationType.CommunityMemberJoined, true) };

        await sut.HandleAsync(NotificationTestData.DefaultUserId, updates, ct);

        await preferenceRepository.DidNotReceive().UpdateAsync(
            Arg.Any<NotificationPreferenceEntity>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task HandleAsync_WhenNoUpdates_DoesNothing()
    {
        var ct = new CancellationToken();

        await sut.HandleAsync(
            NotificationTestData.DefaultUserId,
            Array.Empty<NotificationPreferenceUpdate>(),
            ct);

        await preferenceRepository.DidNotReceive().GetByUserAsync(
            Arg.Any<Guid>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
