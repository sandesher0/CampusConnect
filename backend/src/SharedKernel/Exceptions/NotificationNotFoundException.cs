namespace SharedKernel.Exceptions;

public class NotificationNotFoundException : Exception
{
    public NotificationNotFoundException()
        : base("Notification not found.") { }

    public NotificationNotFoundException(Guid notificationId)
        : base($"Notification {notificationId} was not found.") { }
}
