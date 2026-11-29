namespace Application.Ports;

public interface IMarkAllNotificationsReadUseCase
{
    Task HandleAsync(Guid accountId, CancellationToken cancellationToken);
}
