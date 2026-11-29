

using Modules.Events.Ports;
using Microsoft.Extensions.Logging;
using Modules.Events.Domain;
using Modules.Events.Mapper.ToEntity;

namespace Modules.Events.Facades;


public class CreateEventFacade : ICreateEventFacade
{
    private readonly IEventRepository repository;
    private readonly ILogger<CreateEventFacade> logger;

    public CreateEventFacade(
        IEventRepository repository,
        ILogger<CreateEventFacade> logger
    )
    {
        this.repository = repository;
        this.logger = logger;
    }

    public async Task<Guid> HandleAsync(Event domain, CancellationToken cancellationToken)
    {
        var entity = EventDomainToEntityMapper.ToEntity(domain);
        await repository.AddAsync(entity, cancellationToken);

        return entity.Id;
    }
}