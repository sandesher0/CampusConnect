using Modules.Notifications.Domain;

namespace Modules.Notifications.Ports;

public interface IGetCommunityAudienceFacade
{
    Task<CommunityNotificationAudience> HandleAsync(
        Guid communityId,
        CancellationToken cancellationToken);
}
