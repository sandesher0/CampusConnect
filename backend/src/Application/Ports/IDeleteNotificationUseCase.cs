namespace Application.Ports;

public interface IDeleteNotificationUseCase
{
    Task HandleAsync(Guid accountId, Guid notificationId, CancellationToken cancellationToken);
}
