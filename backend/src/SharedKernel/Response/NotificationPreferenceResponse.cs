using SharedKernel.Constants;

namespace SharedKernel.Response;

public sealed record NotificationPreferenceResponse(
    NotificationType Type,
    bool IsEnabled,
    bool IsDefault,
    bool CanDisable);
