// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Modules.Notifications.Facades;
using Modules.Notifications.Options;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using Xunit;

public class DeleteExpiredNotificationsFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly FixedTimeProvider timeProvider = new(NotificationTestData.DefaultNow);
    private readonly DeleteExpiredNotificationsFacade sut;

    public DeleteExpiredNotificationsFacadeTests()
    {
        var options = Options.Create(new NotificationOptions
        {
            EventReminderWindow = TimeSpan.FromHours(24),
            RetentionPeriod = TimeSpan.FromDays(30)
        });

        sut = new DeleteExpiredNotificationsFacade(
            notificationRepository,
            options,
            timeProvider,
            NullLogger<DeleteExpiredNotificationsFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_UsesRetentionCutoff()
    {
        var ct = new CancellationToken();
        var cutoff = NotificationTestData.DefaultNow.Subtract(TimeSpan.FromDays(30));
        notificationRepository
            .DeleteOldAsync(NotificationTestData.DefaultUserId, cutoff, ct)
            .Returns(3);

        await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        await notificationRepository.Received(1).DeleteOldAsync(
            NotificationTestData.DefaultUserId,
            cutoff,
            ct);
    }
}
