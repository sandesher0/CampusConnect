using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Notifications.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetUnreadNotificationCountUseCase : IGetUnreadNotificationCountUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGenerateDueEventRemindersFacade generateDueEventRemindersFacade;
    private readonly IGetUnreadNotificationCountFacade getUnreadNotificationCountFacade;
    private readonly ILogger<GetUnreadNotificationCountUseCase> logger;

    public GetUnreadNotificationCountUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGenerateDueEventRemindersFacade generateDueEventRemindersFacade,
        IGetUnreadNotificationCountFacade getUnreadNotificationCountFacade,
        ILogger<GetUnreadNotificationCountUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.generateDueEventRemindersFacade = generateDueEventRemindersFacade;
        this.getUnreadNotificationCountFacade = getUnreadNotificationCountFacade;
        this.logger = logger;
    }

    public async Task<UnreadNotificationCountResponse> HandleAsync(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        await generateDueEventRemindersFacade.HandleAsync(userId, cancellationToken);

        var count = await getUnreadNotificationCountFacade.HandleAsync(userId, cancellationToken);

        logger.LogDebug(
            "Unread notification count for UserId={UserId} is {UnreadCount}",
            userId,
            count);

        return new UnreadNotificationCountResponse(count);
    }
}
