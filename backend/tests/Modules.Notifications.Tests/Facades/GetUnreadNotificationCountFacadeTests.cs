// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Modules.Notifications.Facades;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using Shouldly;
using Xunit;

public class GetUnreadNotificationCountFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly GetUnreadNotificationCountFacade sut;

    public GetUnreadNotificationCountFacadeTests()
    {
        sut = new GetUnreadNotificationCountFacade(notificationRepository);
    }

    [Fact]
    public async Task HandleAsync_ReturnsRepositoryCount()
    {
        var ct = new CancellationToken();
        notificationRepository
            .CountUnreadAsync(NotificationTestData.DefaultUserId, ct)
            .Returns(4);

        var count = await sut.HandleAsync(NotificationTestData.DefaultUserId, ct);

        count.ShouldBe(4);
    }
}
