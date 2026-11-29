using Application.Ports;
using Modules.Auth.Ports;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;

namespace Application.UseCase;

public class MarkNotificationReadUseCase : IMarkNotificationReadUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IMarkNotificationReadFacade markNotificationReadFacade;

    public MarkNotificationReadUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IMarkNotificationReadFacade markNotificationReadFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.markNotificationReadFacade = markNotificationReadFacade;
    }

    public async Task HandleAsync(Guid accountId, Guid notificationId, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        await markNotificationReadFacade.HandleAsync(userId, notificationId, cancellationToken);
    }
}
