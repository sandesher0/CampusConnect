using SharedKernel.Constants;

namespace Modules.Notifications.Domain;

public sealed record NotificationPreferenceUpdate(NotificationType Type, bool IsEnabled);
