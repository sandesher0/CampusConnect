namespace Application.Ports;

public interface IMarkNotificationReadUseCase
{
    Task HandleAsync(Guid accountId, Guid notificationId, CancellationToken cancellationToken);
}
