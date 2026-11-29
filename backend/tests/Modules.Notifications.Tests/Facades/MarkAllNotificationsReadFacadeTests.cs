// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Modules.Notifications.Facades;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using Xunit;

public class MarkAllNotificationsReadFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly FixedTimeProvider timeProvider = new(NotificationTestData.DefaultNow);
    private readonly MarkAllNotificationsReadFacade sut;

    public MarkAllNotificationsReadFacadeTests()
    {
        sut = new MarkAllNotificationsReadFacade(
            notificationRepository,
            timeProvider,
            NullLogger<MarkAllNotificationsReadFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_DelegatesToRepository()
    {
        var ct = new CancellationToken();

        await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        await notificationRepository.Received(1).MarkAllReadAsync(
            NotificationTestData.DefaultUserId,
            NotificationTestData.DefaultNow,
            ct);
    }
}
