using Application.Ports;
using Modules.Auth.Ports;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;

namespace Application.UseCase;

public class UpdateNotificationPreferencesUseCase : IUpdateNotificationPreferencesUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IUpdateNotificationPreferencesFacade updateNotificationPreferencesFacade;

    public UpdateNotificationPreferencesUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IUpdateNotificationPreferencesFacade updateNotificationPreferencesFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.updateNotificationPreferencesFacade = updateNotificationPreferencesFacade;
    }

    public async Task HandleAsync(
        Guid accountId,
        IReadOnlyList<NotificationPreferenceUpdate> preferences,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        await updateNotificationPreferencesFacade.HandleAsync(userId, preferences, cancellationToken);
    }
}
