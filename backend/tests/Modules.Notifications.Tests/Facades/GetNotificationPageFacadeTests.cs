// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Modules.Notifications.Facades;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Entities;
using Shouldly;
using Xunit;

public class GetNotificationPageFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly GetNotificationPageFacade sut;

    public GetNotificationPageFacadeTests()
    {
        sut = new GetNotificationPageFacade(notificationRepository);
    }

    [Fact]
    public async Task HandleAsync_MapsRepositoryPageToResponses()
    {
        var ct = new CancellationToken();
        var page = new PageRequest { Page = 2, PageSize = 5 };
        var entity = NotificationTestData.CreateNotificationEntity();
        notificationRepository
            .GetByRecipientAsync(NotificationTestData.DefaultUserId, true, page, ct)
            .Returns(new PagedResult<NotificationEntity>([entity], 11, 2, 5));

        var result = await sut.HandleAsync(NotificationTestData.DefaultUserId, true, page, ct);

        result.totalCount.ShouldBe(11);
        result.page.ShouldBe(2);
        result.pageSize.ShouldBe(5);
        result.Items.Count.ShouldBe(1);
        result.Items[0].Id.ShouldBe(entity.Id);
        result.Items[0].Type.ShouldBe(entity.Type);
        result.Items[0].Title.ShouldBe(entity.Title);
    }
}
