using SharedKernel.Response;

namespace Application.Ports;

public interface IGetNotificationPreferencesUseCase
{
    Task<IReadOnlyList<NotificationPreferenceResponse>> HandleAsync(
        Guid accountId,
        CancellationToken cancellationToken);
}
