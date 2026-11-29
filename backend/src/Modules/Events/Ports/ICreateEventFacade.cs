

using Modules.Events.Domain;

namespace Modules.Events.Ports;

public interface ICreateEventFacade
{
    Task<Guid> HandleAsync(Event domain, CancellationToken cancellationToken);
}