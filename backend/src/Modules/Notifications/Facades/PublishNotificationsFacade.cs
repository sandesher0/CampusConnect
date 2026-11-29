using Microsoft.Extensions.Logging;
using Modules.Notifications.Domain;
using Modules.Notifications.Mappers.ToEntity;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;

namespace Modules.Notifications.Facades;

public class PublishNotificationsFacade : IPublishNotificationsFacade
{
    private readonly INotificationRepository notificationRepository;
    private readonly INotificationPreferenceRepository preferenceRepository;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<PublishNotificationsFacade> logger;

    public PublishNotificationsFacade(
        INotificationRepository notificationRepository,
        INotificationPreferenceRepository preferenceRepository,
        TimeProvider timeProvider,
        ILogger<PublishNotificationsFacade> logger)
    {
        this.notificationRepository = notificationRepository;
        this.preferenceRepository = preferenceRepository;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(
        IReadOnlyCollection<NotificationDraft> drafts,
        CancellationToken cancellationToken)
    {
        if (drafts.Count == 0)
        {
            return;
        }

        var candidates = drafts
            .Where(draft =>
                draft.ActorUserId != draft.RecipientUserId ||
                NotificationTypeDefaults.AllowsSelfNotification(draft.Type))
            .ToList();

        if (candidates.Count == 0)
        {
            return;
        }

        var recipientUserIds = candidates
            .Select(draft => draft.RecipientUserId)
            .Distinct()
            .ToList();

        var types = candidates
            .Select(draft => draft.Type)
            .Distinct()
            .ToList();

        var preferences = await preferenceRepository.GetByUsersAndTypesAsync(
            recipientUserIds,
            types,
            cancellationToken) ?? Array.Empty<NotificationPreferenceEntity>();

        var disabledPreferences = preferences
            .Where(preference => !preference.IsEnabled)
            .Select(preference => (preference.UserId, preference.Type))
            .ToHashSet();

        var eligible = candidates
            .Where(draft =>
                !NotificationTypeDefaults.CanDisable(draft.Type) ||
                !disabledPreferences.Contains((draft.RecipientUserId, draft.Type)))
            .ToList();

        if (eligible.Count == 0)
        {
            return;
        }

        var existingDedupeKeys = await GetExistingDedupeKeysAsync(eligible, cancellationToken);

        var seenDedupeKeys = new HashSet<(Guid RecipientUserId, string DedupeKey)>();
        var createdAt = timeProvider.GetUtcNow();
        var notifications = new List<NotificationEntity>();

        foreach (var draft in eligible)
        {
            if (!string.IsNullOrWhiteSpace(draft.DedupeKey))
            {
                var key = (draft.RecipientUserId, draft.DedupeKey);
                if (existingDedupeKeys.Contains(key) || !seenDedupeKeys.Add(key))
                {
                    continue;
                }
            }

            notifications.Add(NotificationDraftToEntity.ToEntity(draft, createdAt));
        }

        if (notifications.Count == 0)
        {
            logger.LogDebug("No notification rows to persist after preference and dedupe filtering.");
            return;
        }

        await notificationRepository.AddRangeAsync(notifications, cancellationToken);

        logger.LogInformation(
            "Staged {NotificationCount} notifications of types {NotificationTypes}",
            notifications.Count,
            string.Join(",", notifications.Select(notification => notification.Type).Distinct()));
    }

    private async Task<HashSet<(Guid RecipientUserId, string DedupeKey)>> GetExistingDedupeKeysAsync(
        IReadOnlyCollection<NotificationDraft> drafts,
        CancellationToken cancellationToken)
    {
        var keys = drafts
            .Where(draft => !string.IsNullOrWhiteSpace(draft.DedupeKey))
            .Select(draft => draft.DedupeKey!)
            .Distinct()
            .ToList();

        if (keys.Count == 0)
        {
            return new HashSet<(Guid RecipientUserId, string DedupeKey)>();
        }

        var recipientUserIds = drafts
            .Select(draft => draft.RecipientUserId)
            .Distinct()
            .ToList();

        var existing = await notificationRepository.GetExistingDedupeKeysAsync(
            recipientUserIds,
            keys,
            cancellationToken) ?? Array.Empty<NotificationDedupeKey>();

        return existing
            .Select(entry => (entry.RecipientUserId, entry.DedupeKey))
            .ToHashSet();
    }
}
