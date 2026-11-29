using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Modules.Notifications.Constants;
using Modules.Notifications.Domain;
using Modules.Notifications.Options;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Interfaces;

namespace Modules.Notifications.Facades;

public class GenerateDueEventRemindersFacade : IGenerateDueEventRemindersFacade
{
    private readonly IGetDueEventRemindersFacade getDueEventRemindersFacade;
    private readonly IPublishNotificationsFacade publishNotificationsFacade;
    private readonly IUnitOfWork unitOfWork;
    private readonly IOptions<NotificationOptions> options;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<GenerateDueEventRemindersFacade> logger;

    public GenerateDueEventRemindersFacade(
        IGetDueEventRemindersFacade getDueEventRemindersFacade,
        IPublishNotificationsFacade publishNotificationsFacade,
        IUnitOfWork unitOfWork,
        IOptions<NotificationOptions> options,
        TimeProvider timeProvider,
        ILogger<GenerateDueEventRemindersFacade> logger)
    {
        this.getDueEventRemindersFacade = getDueEventRemindersFacade;
        this.publishNotificationsFacade = publishNotificationsFacade;
        this.unitOfWork = unitOfWork;
        this.options = options;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var reminderWindow = options.Value.EventReminderWindow;
        var windowEnd = now.Add(reminderWindow);

        var dueReminders = await getDueEventRemindersFacade.HandleAsync(
            userId,
            now,
            reminderWindow,
            cancellationToken);

        var eligibleReminders = dueReminders
            .Where(reminder => reminder.EventDate > now && reminder.EventDate <= windowEnd)
            .ToList();

        if (eligibleReminders.Count == 0)
        {
            return;
        }

        var drafts = eligibleReminders
            .Select(reminder => new NotificationDraft(
                RecipientUserId: userId,
                Type: NotificationType.EventStartingSoon,
                ActorUserId: null,
                CommunityId: reminder.CommunityId,
                EventId: reminder.EventId,
                Title: NotificationTemplates.EventStartingSoonTitle,
                Message: NotificationTemplates.EventStartingSoonMessage(reminder.Title, reminder.EventDate),
                DedupeKey: $"reminder:{reminder.EventId}"))
            .ToList();

        await publishNotificationsFacade.HandleAsync(drafts, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Generated {ReminderCount} event reminders for UserId={UserId}",
            drafts.Count,
            userId);
    }
}
