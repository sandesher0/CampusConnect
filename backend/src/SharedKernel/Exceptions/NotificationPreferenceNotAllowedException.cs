using SharedKernel.Constants;

namespace SharedKernel.Exceptions;

public class NotificationPreferenceNotAllowedException : Exception
{
    public NotificationPreferenceNotAllowedException(NotificationType type)
        : base($"Notification type '{type}' cannot be disabled.")
    {
        NotificationType = type;
    }

    public NotificationType NotificationType { get; }
}
