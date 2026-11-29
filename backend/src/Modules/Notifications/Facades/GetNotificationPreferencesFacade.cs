using Modules.Notifications.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Response;

namespace Modules.Notifications.Facades;

public class GetNotificationPreferencesFacade : IGetNotificationPreferencesFacade
{
    private readonly INotificationPreferenceRepository preferenceRepository;

    public GetNotificationPreferencesFacade(INotificationPreferenceRepository preferenceRepository)
    {
        this.preferenceRepository = preferenceRepository;
    }

    public async Task<IReadOnlyList<NotificationPreferenceResponse>> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var preferences = await preferenceRepository.GetByUserAsync(userId, cancellationToken)
            ?? Array.Empty<NotificationPreferenceEntity>();

        var preferencesByType = preferences.ToDictionary(preference => preference.Type);

        return NotificationTypeDefaults.AllTypes
            .Select(type =>
            {
                var hasExplicitPreference = preferencesByType.TryGetValue(type, out var preference);

                return new NotificationPreferenceResponse(
                    type,
                    hasExplicitPreference
                        ? preference!.IsEnabled
                        : NotificationTypeDefaults.IsEnabledByDefault(type),
                    !hasExplicitPreference,
                    NotificationTypeDefaults.CanDisable(type));
            })
            .ToList();
    }
}
