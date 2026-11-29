using Application.Ports;
using Modules.Auth.Ports;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;

namespace Application.UseCase;

public class MarkAllNotificationsReadUseCase : IMarkAllNotificationsReadUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IMarkAllNotificationsReadFacade markAllNotificationsReadFacade;

    public MarkAllNotificationsReadUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IMarkAllNotificationsReadFacade markAllNotificationsReadFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.markAllNotificationsReadFacade = markAllNotificationsReadFacade;
    }

    public async Task HandleAsync(Guid accountId, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        await markAllNotificationsReadFacade.HandleAsync(userId, cancellationToken);
    }
}
