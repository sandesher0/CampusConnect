using Modules.Users.Domain;

namespace Modules.Users.Ports;

public interface IUpdateProfileFacade
{
    Task HandleAsync(Guid accountId, UpdateProfile profile, CancellationToken cancellationToken);
}
