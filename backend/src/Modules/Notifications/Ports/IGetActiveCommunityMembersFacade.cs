using Modules.Notifications.Domain;

namespace Modules.Notifications.Ports;

public interface IGetActiveCommunityMembersFacade
{
    Task<CommunityActiveMembers> HandleAsync(
        Guid communityId,
        CancellationToken cancellationToken);
}
