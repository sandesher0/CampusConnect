using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetNotificationsUseCase : IGetNotificationsUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGenerateDueEventRemindersFacade generateDueEventRemindersFacade;
    private readonly IDeleteExpiredNotificationsFacade deleteExpiredNotificationsFacade;
    private readonly IGetNotificationPageFacade getNotificationPageFacade;
    private readonly ILogger<GetNotificationsUseCase> logger;

    public GetNotificationsUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGenerateDueEventRemindersFacade generateDueEventRemindersFacade,
        IDeleteExpiredNotificationsFacade deleteExpiredNotificationsFacade,
        IGetNotificationPageFacade getNotificationPageFacade,
        ILogger<GetNotificationsUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.generateDueEventRemindersFacade = generateDueEventRemindersFacade;
        this.deleteExpiredNotificationsFacade = deleteExpiredNotificationsFacade;
        this.getNotificationPageFacade = getNotificationPageFacade;
        this.logger = logger;
    }

    public async Task<PagedResult<NotificationResponse>> HandleAsync(
        Guid accountId,
        bool unreadOnly,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);

        await generateDueEventRemindersFacade.HandleAsync(userId, cancellationToken);
        await deleteExpiredNotificationsFacade.HandleAsync(userId, cancellationToken);

        var notifications = await getNotificationPageFacade.HandleAsync(
            userId,
            unreadOnly,
            page,
            cancellationToken);

        logger.LogInformation(
            "Retrieved {NotificationCount} notifications for UserId={UserId}, UnreadOnly={UnreadOnly}",
            notifications.totalCount,
            userId,
            unreadOnly);

        return notifications;
    }
}
