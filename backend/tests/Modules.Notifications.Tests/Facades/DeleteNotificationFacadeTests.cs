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

public class DeleteNotificationFacadeTests
{
    private readonly INotificationRepository notificationRepository = Substitute.For<INotificationRepository>();
    private readonly IUnitOfWork unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly DeleteNotificationFacade sut;

    public DeleteNotificationFacadeTests()
    {
        sut = new DeleteNotificationFacade(
            notificationRepository,
            unitOfWork,
            NullLogger<DeleteNotificationFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenNotificationMissing_Throws()
    {
        var ct = new CancellationToken();
        notificationRepository
            .GetByIdForRecipientAsync(NotificationTestData.DefaultNotificationId, NotificationTestData.DefaultUserId, ct)
            .Returns((NotificationEntity?)null);

        await Should.ThrowAsync<NotificationNotFoundException>(
            () => sut.HandleAsync(
                NotificationTestData.DefaultUserId,
                NotificationTestData.DefaultNotificationId,
                ct));

        await unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenNotificationExists_DeletesAndSaves()
    {
        var ct = new CancellationToken();
        var entity = NotificationTestData.CreateNotificationEntity();
        notificationRepository
            .GetByIdForRecipientAsync(entity.Id, NotificationTestData.DefaultUserId, ct)
            .Returns(entity);

        await sut.HandleAsync(NotificationTestData.DefaultUserId, entity.Id, ct);

        await notificationRepository.Received(1).DeleteAsync(entity, ct);
        await unitOfWork.Received(1).SaveChangesAsync(ct);
    }
}
