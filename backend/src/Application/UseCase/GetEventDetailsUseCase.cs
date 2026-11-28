using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using Modules.Events.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetEventDetailsUseCase : IGetEventDetailsUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGetEventFacade getEventFacade;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ILogger<GetEventDetailsUseCase> logger;

    public GetEventDetailsUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGetEventFacade getEventFacade,
        ICommunityMemberRepository communityMemberRepository,
        ILogger<GetEventDetailsUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.getEventFacade = getEventFacade;
        this.communityMemberRepository = communityMemberRepository;
        this.logger = logger;
    }

    public async Task<EventDetailResponse> HandleAsync(Guid accountId, Guid eventId, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        var eventDetail = await getEventFacade.HandleAsync(eventId, cancellationToken);
        var membership = await communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(eventDetail.CommunityId, userId.Value, cancellationToken);
        var isMember = membership?.Status == CommunityMemberStatus.Active;
        var hasPendingRequest = membership?.Status == CommunityMemberStatus.PendingApproval;
        var isCreator = eventDetail.CreatedBy == userId.Value;

        if (eventDetail.Visibility == EventVisibility.Private && !isMember && !isCreator)
        {
            logger.LogWarning(
                "Private event {EventId} access denied for user {UserId} in community {CommunityId}.",
                eventId,
                userId,
                eventDetail.CommunityId);

            throw new EventNotFoundException(eventId);
        }

        logger.LogDebug(
            "Event details resolved. EventId={EventId}, CommunityId={CommunityId}, UserId={UserId}, MembershipStatus={MembershipStatus}",
            eventId,
            eventDetail.CommunityId,
            userId,
            membership?.Status);

        return eventDetail with
        {
            CurrentUserIsCommunityMember = isMember,
            CurrentUserHasPendingCommunityJoinRequest = hasPendingRequest,
            CanCurrentUserJoinCommunityDirectly = membership is null && eventDetail.OrganizerCommunity.CommunityType == CommunityType.Public,
            CommunityJoinRequirementMessage = isMember
                ? null
                : hasPendingRequest
                    ? "Your community join request is pending admin approval."
                    : eventDetail.OrganizerCommunity.CommunityType == CommunityType.Public
                    ? "You need to join the community before joining this event."
                    : "You need a private community invite and admin approval before joining this event."
        };
    }
}
