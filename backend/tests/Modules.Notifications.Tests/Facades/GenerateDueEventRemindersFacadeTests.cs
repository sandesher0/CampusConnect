// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Modules.Notifications.Domain;
using Modules.Notifications.Facades;
using Modules.Notifications.Options;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Interfaces;
using Xunit;

public class GenerateDueEventRemindersFacadeTests
{
    private readonly IGetDueEventRemindersFacade getDueEventRemindersFacade = Substitute.For<IGetDueEventRemindersFacade>();
    private readonly IPublishNotificationsFacade publishNotificationsFacade = Substitute.For<IPublishNotificationsFacade>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly FixedTimeProvider timeProvider = new(NotificationTestData.DefaultNow);
    private readonly GenerateDueEventRemindersFacade sut;

    public GenerateDueEventRemindersFacadeTests()
    {
        var options = Options.Create(new NotificationOptions
        {
            EventReminderWindow = TimeSpan.FromHours(24),
            RetentionPeriod = TimeSpan.FromDays(30)
        });

        sut = new GenerateDueEventRemindersFacade(
            getDueEventRemindersFacade,
            publishNotificationsFacade,
            unitOfWork,
            options,
            timeProvider,
            NullLogger<GenerateDueEventRemindersFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenNoDueReminders_DoesNotPublishOrSave()
    {
        var ct = new CancellationToken();
        getDueEventRemindersFacade
            .HandleAsync(
                NotificationTestData.DefaultUserId,
                NotificationTestData.DefaultNow,
                TimeSpan.FromHours(24),
                ct)
            .Returns(Array.Empty<DueEventReminder>());

        await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        await publishNotificationsFacade.DidNotReceive().HandleAsync(
            Arg.Any<IReadOnlyCollection<NotificationDraft>>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenEventWithinWindow_PublishesReminderAndSaves()
    {
        var ct = new CancellationToken();
        var eventDate = NotificationTestData.DefaultNow.AddHours(2);
        getDueEventRemindersFacade
            .HandleAsync(
                NotificationTestData.DefaultUserId,
                NotificationTestData.DefaultNow,
                TimeSpan.FromHours(24),
                ct)
            .Returns(new[]
            {
                new DueEventReminder(
                    NotificationTestData.DefaultEventId,
                    NotificationTestData.DefaultCommunityId,
                    "Campus Hackathon",
                    eventDate)
            });

        await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        await publishNotificationsFacade.Received(1).HandleAsync(
            Arg.Is<IReadOnlyCollection<NotificationDraft>>(drafts =>
                drafts.Count == 1 &&
                drafts.Single().RecipientUserId == NotificationTestData.DefaultUserId &&
                drafts.Single().Type == NotificationType.EventStartingSoon &&
                drafts.Single().EventId == NotificationTestData.DefaultEventId &&
                drafts.Single().CommunityId == NotificationTestData.DefaultCommunityId &&
                drafts.Single().DedupeKey == $"reminder:{NotificationTestData.DefaultEventId}"),
            ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task HandleAsync_WhenEventOutsideWindow_DoesNotPublish()
    {
        var ct = new CancellationToken();
        getDueEventRemindersFacade
            .HandleAsync(
                NotificationTestData.DefaultUserId,
                NotificationTestData.DefaultNow,
                TimeSpan.FromHours(24),
                ct)
            .Returns(new[]
            {
                new DueEventReminder(
                    NotificationTestData.DefaultEventId,
                    NotificationTestData.DefaultCommunityId,
                    "Campus Hackathon",
                    NotificationTestData.DefaultNow.AddHours(48))
            });

        await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        await publishNotificationsFacade.DidNotReceive().HandleAsync(
            Arg.Any<IReadOnlyCollection<NotificationDraft>>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
