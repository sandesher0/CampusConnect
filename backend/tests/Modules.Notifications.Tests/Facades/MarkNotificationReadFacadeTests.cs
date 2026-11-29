// Ref: workflow.md §0 AI Development Guidelines | Feature: Modules.Notifications.Facades
namespace Modules.Notifications.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Modules.Notifications.Facades;
using Modules.Notifications.Ports;
using Modules.Notifications.Tests.TestData;
using NSubstitute;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;
using Shouldly;
using Xunit;

public class MarkNotificationReadFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly FixedTimeProvider timeProvider = new(NotificationTestData.DefaultNow);
    private readonly MarkNotificationReadFacade sut;

    public MarkNotificationReadFacadeTests()
    {
        sut = new MarkNotificationReadFacade(
            notificationRepository,
            unitOfWork,
            timeProvider,
            NullLogger<MarkNotificationReadFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenNotificationMissing_Throws()
    {
        var ct = new CancellationToken();
        notificationRepository
            .GetByIdForRecipientAsync(NotificationTestData.DefaultNotificationId, NotificationTestData.DefaultUserId, ct)
            .Returns((NotificationEntity?)null);

        var ex = await Should.ThrowAsync<NotificationNotFoundException>(
            () => sut.HandleAsync(
                NotificationTestData.DefaultUserId,
                NotificationTestData.DefaultNotificationId,
                ct));

        ex.Message.ShouldContain(NotificationTestData.DefaultNotificationId.ToString());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenAlreadyRead_DoesNotUpdateOrSave()
    {
        var ct = new CancellationToken();
        var entity = NotificationTestData.CreateNotificationEntity(isRead: true);
        notificationRepository
            .GetByIdForRecipientAsync(entity.Id, NotificationTestData.DefaultUserId, ct)
            .Returns(entity);

        await sut.HandleAsync(NotificationTestData.DefaultUserId, entity.Id, ct);

        await notificationRepository.DidNotReceive().UpdateAsync(
            Arg.Any<NotificationEntity>(),
            Arg.Any<CancellationToken>());
        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenUnread_MarksReadAndSaves()
    {
        var ct = new CancellationToken();
        var entity = NotificationTestData.CreateNotificationEntity(isRead: false);
        notificationRepository
            .GetByIdForRecipientAsync(entity.Id, NotificationTestData.DefaultUserId, ct)
            .Returns(entity);

        await sut.HandleAsync(NotificationTestData.DefaultUserId, entity.Id, ct);

        entity.IsRead.ShouldBeTrue();
        entity.ReadAt.ShouldBe(NotificationTestData.DefaultNow);
        await notificationRepository.Received(1).UpdateAsync(entity, ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }
}
