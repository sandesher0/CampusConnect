using Application.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using Modules.Events.Mapper.ToResponse;
using Modules.Events.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetCommunityEventsUseCase : IGetCommunityEventsUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly ICommunityRepository communityRepository;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly IEventRepository eventRepository;
    private readonly ILogger<GetCommunityEventsUseCase> logger;

    public GetCommunityEventsUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        ICommunityRepository communityRepository,
        ICommunityMemberRepository communityMemberRepository,
        IEventRepository eventRepository,
        ILogger<GetCommunityEventsUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.communityRepository = communityRepository;
        this.communityMemberRepository = communityMemberRepository;
        this.eventRepository = eventRepository;
        this.logger = logger;
    }

    public async Task<PagedResult<EventSummaryResponse>> HandleAsync(
        Guid accountId,
        Guid communityId,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        var community = await communityRepository.GetByIdAsync(communityId, cancellationToken);
        if (community is null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        var membership = await communityMemberRepository
            .GetAnyByCommunityIdAndUserIdAsync(communityId, userId.Value, cancellationToken);
        var isMember = membership?.Status == CommunityMemberStatus.Active;
        var isCreator = community.CreatedBy == userId.Value;

        if (community.CommunityType == CommunityType.Private && !isMember && !isCreator)
        {
            logger.LogWarning(
                "Community events access denied for user {UserId} in private community {CommunityId}.",
                userId,
                communityId);

            throw new ForbiddenException("You must be a member of this community to view its events.");
        }

        var publicOnly = community.CommunityType == CommunityType.Public && !isMember;
        var events = await eventRepository.GetByCommunityIdAsync(
            communityId,
            page,
            publicOnly,
            cancellationToken);

        logger.LogDebug(
            "Retrieved {EventCount} events for community {CommunityId}. UserId={UserId}, PublicOnly={PublicOnly}",
            events.totalCount,
            communityId,
            userId,
            publicOnly);

        return events.Map(EventDomainToSummaryResponse.ToResponse);
    }
}
