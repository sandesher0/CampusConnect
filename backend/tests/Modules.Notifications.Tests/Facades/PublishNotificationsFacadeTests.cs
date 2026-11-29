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
using Shouldly;
using Xunit;

public class PublishNotificationsFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly INotificationPreferenceRepository preferenceRepository = Substitute.For<INotificationPreferenceRepository>();
    private readonly FixedTimeProvider timeProvider = new(NotificationTestData.DefaultNow);
    private readonly PublishNotificationsFacade sut;

    public PublishNotificationsFacadeTests()
    {
        preferenceRepository
            .GetByUsersAndTypesAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(),
                Arg.Any<IReadOnlyCollection<NotificationType>>(),
                Arg.Any<CancellationToken>())
            .Returns(Array.Empty<NotificationPreferenceEntity>());

        notificationRepository
            .GetExistingDedupeKeysAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(),
                Arg.Any<IReadOnlyCollection<string>>(),
                Arg.Any<CancellationToken>())
            .Returns(Array.Empty<NotificationDedupeKey>());

        sut = new PublishNotificationsFacade(
            notificationRepository,
            preferenceRepository,
            timeProvider,
            NullLogger<PublishNotificationsFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenNoDrafts_DoesNothing()
    {
        var ct = new CancellationToken();

        await sut.HandleAsync(Array.Empty<NotificationDraft>(), ct);

        await preferenceRepository.DidNotReceive().GetByUsersAndTypesAsync(
            Arg.Any<IReadOnlyCollection<Guid>>(),
            Arg.Any<IReadOnlyCollection<NotificationType>>(),
            Arg.Any<CancellationToken>());
        await notificationRepository.DidNotReceive().AddRangeAsync(
            Arg.Any<IReadOnlyCollection<NotificationEntity>>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenActorIsRecipientAndSelfNotificationNotAllowed_Skips()
    {
        var ct = new CancellationToken();
        var draft = NotificationTestData.CreateDraft(
            recipientUserId: NotificationTestData.DefaultUserId,
            actorUserId: NotificationTestData.DefaultUserId,
            type: NotificationType.CommunityMemberJoined);

        await sut.HandleAsync([draft], ct);

        await preferenceRepository.DidNotReceive().GetByUsersAndTypesAsync(
            Arg.Any<IReadOnlyCollection<Guid>>(),
            Arg.Any<IReadOnlyCollection<NotificationType>>(),
            Arg.Any<CancellationToken>());
        await notificationRepository.DidNotReceive().AddRangeAsync(
            Arg.Any<IReadOnlyCollection<NotificationEntity>>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenRecipientDisabledType_Skips()
    {
        var ct = new CancellationToken();
        var draft = NotificationTestData.CreateDraft(type: NotificationType.CommunityMemberJoined);
        preferenceRepository
            .GetByUsersAndTypesAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(),
                Arg.Any<IReadOnlyCollection<NotificationType>>(),
                ct)
            .Returns(new[]
            {
                NotificationTestData.CreatePreferenceEntity(
                    type: NotificationType.CommunityMemberJoined,
                    isEnabled: false)
            });

        await sut.HandleAsync([draft], ct);

        await notificationRepository.DidNotReceive().AddRangeAsync(
            Arg.Any<IReadOnlyCollection<NotificationEntity>>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenTypeCannotBeDisabled_PublishesDespiteStoredPreference()
    {
        var ct = new CancellationToken();
        var draft = NotificationTestData.CreateDraft(
            recipientUserId: NotificationTestData.DefaultUserId,
            actorUserId: NotificationTestData.DefaultUserId,
            type: NotificationType.PasswordChanged);
        preferenceRepository
            .GetByUsersAndTypesAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(),
                Arg.Any<IReadOnlyCollection<NotificationType>>(),
                ct)
            .Returns(new[]
            {
                NotificationTestData.CreatePreferenceEntity(
                    type: NotificationType.PasswordChanged,
                    isEnabled: false)
            });

        await sut.HandleAsync([draft], ct);

        await notificationRepository.Received(1).AddRangeAsync(
            Arg.Is<IReadOnlyCollection<NotificationEntity>>(entities =>
                entities.Count == 1 && entities.Single().Type == NotificationType.PasswordChanged),
            ct);
    }

    [Fact]
    public async Task HandleAsync_WhenDedupeKeyAlreadyExists_Skips()
    {
        var ct = new CancellationToken();
        var draft = NotificationTestData.CreateDraft(dedupeKey: "reminder:event");
        notificationRepository
            .GetExistingDedupeKeysAsync(
                Arg.Any<IReadOnlyCollection<Guid>>(),
                Arg.Any<IReadOnlyCollection<string>>(),
                ct)
            .Returns(new[]
            {
                new NotificationDedupeKey(NotificationTestData.DefaultUserId, "reminder:event")
            });

        await sut.HandleAsync([draft], ct);

        await notificationRepository.DidNotReceive().AddRangeAsync(
            Arg.Any<IReadOnlyCollection<NotificationEntity>>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenDuplicateDedupeKeysInBatch_AddsOnlyOne()
    {
        var ct = new CancellationToken();
        var drafts = new[]
        {
            NotificationTestData.CreateDraft(dedupeKey: "reminder:event"),
            NotificationTestData.CreateDraft(dedupeKey: "reminder:event")
        };

        await sut.HandleAsync(drafts, ct);

        await notificationRepository.Received(1).AddRangeAsync(
            Arg.Is<IReadOnlyCollection<NotificationEntity>>(entities => entities.Count == 1),
            ct);
    }

    [Fact]
    public async Task HandleAsync_WhenEligible_AddsMappedEntitiesWithCurrentTimestamp()
    {
        var ct = new CancellationToken();
        var draft = NotificationTestData.CreateDraft();

        await sut.HandleAsync([draft], ct);

        await notificationRepository.Received(1).AddRangeAsync(
            Arg.Is<IReadOnlyCollection<NotificationEntity>>(entities =>
                entities.Count == 1 &&
                entities.Single().RecipientUserId == draft.RecipientUserId &&
                entities.Single().Type == draft.Type &&
                entities.Single().ActorUserId == draft.ActorUserId &&
                entities.Single().CommunityId == draft.CommunityId &&
                entities.Single().Title == draft.Title &&
                entities.Single().Message == draft.Message &&
                entities.Single().IsRead == false &&
                entities.Single().CreatedAt == NotificationTestData.DefaultNow),
            ct);
    }
}
