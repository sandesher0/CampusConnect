using Application.Ports;
using Communities.Ports;
using Microsoft.Extensions.Logging;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Application.UseCase;

public class GetCommunityDetailsUseCase : IGetCommunityDetailsUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly IGetCommunityFacade getCommunityFacade;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ILogger<GetCommunityDetailsUseCase> logger;

    public GetCommunityDetailsUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        IGetCommunityFacade getCommunityFacade,
        ICommunityMemberRepository communityMemberRepository,
        ILogger<GetCommunityDetailsUseCase> logger)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.getCommunityFacade = getCommunityFacade;
        this.communityMemberRepository = communityMemberRepository;
        this.logger = logger;
    }

    public async Task<CommunityDetailResponse> HandleAsync(Guid accountId, Guid communityId, PageRequest page, CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        var community = await getCommunityFacade.HandleAsync(communityId, page, cancellationToken)
            ?? throw new CommunityNotFoundException(communityId);

        var membership = await communityMemberRepository.GetAnyByCommunityIdAndUserIdAsync(communityId, userId.Value, cancellationToken);

        logger.LogDebug(
            "Community details resolved. CommunityId={CommunityId}, UserId={UserId}, MembershipStatus={Status}",
            communityId,
            userId,
            membership?.Status);

        return community with
        {
            CurrentUserIsMember = membership?.Status == CommunityMemberStatus.Active,
            CurrentUserHasPendingJoinRequest = membership?.Status == CommunityMemberStatus.PendingApproval,
            CanCurrentUserJoinDirectly = membership is null && community.CommunityType == CommunityType.Public,
            RequiresInviteToJoin = membership is null && community.CommunityType == CommunityType.Private
        };
    }
}
