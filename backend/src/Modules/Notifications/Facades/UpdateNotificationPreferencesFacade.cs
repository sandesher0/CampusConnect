using Microsoft.Extensions.Logging;
using Modules.Notifications.Domain;
using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Modules.Notifications.Facades;

public class UpdateNotificationPreferencesFacade : IUpdateNotificationPreferencesFacade
{
    private readonly INotificationPreferenceRepository preferenceRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<UpdateNotificationPreferencesFacade> logger;

    public UpdateNotificationPreferencesFacade(
        INotificationPreferenceRepository preferenceRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<UpdateNotificationPreferencesFacade> logger)
    {
        this.preferenceRepository = preferenceRepository;
        this.unitOfWork = unitOfWork;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(
        Guid userId,
        IReadOnlyList<NotificationPreferenceUpdate> updates,
        CancellationToken cancellationToken)
    {
        if (updates.Count == 0)
        {
            return;
        }

        var preferences = await preferenceRepository.GetByUserAsync(userId, cancellationToken)
            ?? Array.Empty<NotificationPreferenceEntity>();

        var preferencesByType = preferences.ToDictionary(preference => preference.Type);
        var updatedAt = timeProvider.GetUtcNow();

        foreach (var update in updates)
        {
            if (!update.IsEnabled && !NotificationTypeDefaults.CanDisable(update.Type))
            {
                throw new NotificationPreferenceNotAllowedException(update.Type);
            }

            if (preferencesByType.TryGetValue(update.Type, out var preference))
            {
                if (preference.IsEnabled == update.IsEnabled)
                {
                    continue;
                }

                preference.IsEnabled = update.IsEnabled;
                preference.UpdatedAt = updatedAt;
                await preferenceRepository.UpdateAsync(preference, cancellationToken);
                continue;
            }

            await preferenceRepository.AddAsync(
                new NotificationPreferenceEntity
                {
                    Id = Guid.CreateVersion7(),
                    UserId = userId,
                    Type = update.Type,
                    IsEnabled = update.IsEnabled,
                    UpdatedAt = updatedAt
                },
                cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Notification preferences updated for UserId={UserId}, PreferenceCount={PreferenceCount}",
            userId,
            updates.Count);
    }
}
