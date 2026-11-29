using Application.Ports;
using Modules.Auth.Ports;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetNotificationPreferencesUseCase : IGetNotificationPreferencesUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGetNotificationPreferencesFacade getNotificationPreferencesFacade;

    public GetNotificationPreferencesUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGetNotificationPreferencesFacade getNotificationPreferencesFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.getNotificationPreferencesFacade = getNotificationPreferencesFacade;
    }

    public async Task<IReadOnlyList<NotificationPreferenceResponse>> HandleAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        return await getNotificationPreferencesFacade.HandleAsync(userId, cancellationToken);
    }
}
