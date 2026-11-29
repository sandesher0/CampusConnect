using Application.Ports;
using Modules.Auth.Ports;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;

namespace Application.UseCase;

public class DeleteNotificationUseCase : IDeleteNotificationUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IDeleteNotificationFacade deleteNotificationFacade;

    public DeleteNotificationUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IDeleteNotificationFacade deleteNotificationFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.deleteNotificationFacade = deleteNotificationFacade;
    }

    public async Task HandleAsync(Guid accountId, Guid notificationId, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        await deleteNotificationFacade.HandleAsync(userId, notificationId, cancellationToken);
    }
}
