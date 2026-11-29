namespace Application.Ports;

public interface ICreateCommunityPostUseCase
{
    Task HandleAsync(
        Guid accountId,
        Guid communityId,
        string content,
        CancellationToken cancellationToken);
}
