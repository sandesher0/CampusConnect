using Microsoft.Extensions.Logging;
using Modules.Communities.Domain;
using Modules.Communities.Mapper.ToEntities;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;

namespace Modules.Communities.Facades;

public class JoinPrivateCommunityByInviteFacade : IJoinPrivateCommunityByInviteFacade
{
    private readonly ICommunityInviteRepository communityInviteRepository;
    private readonly ICommunityRepository communityRepository;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ICommunityMembershipEligibilityFacade communityMembershipEligibilityFacade;
    private readonly ILogger<JoinPrivateCommunityByInviteFacade> logger;

    public JoinPrivateCommunityByInviteFacade(
        ICommunityInviteRepository communityInviteRepository,
        ICommunityRepository communityRepository,
        ICommunityMemberRepository communityMemberRepository,
        ICommunityMembershipEligibilityFacade communityMembershipEligibilityFacade,
        ILogger<JoinPrivateCommunityByInviteFacade> logger)
    {
        this.communityInviteRepository = communityInviteRepository;
        this.communityRepository = communityRepository;
        this.communityMemberRepository = communityMemberRepository;
        this.communityMembershipEligibilityFacade = communityMembershipEligibilityFacade;
        this.logger = logger;
    }

    public async Task<CommunityInviteJoinResult> HandleAsync(
        string inviteToken,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var inviteEntity = await communityInviteRepository.GetByTokenAsync(inviteToken, cancellationToken);
        if (inviteEntity is null)
        {
            throw new InvalidInviteException();
        }

        if (inviteEntity.UsedAt is not null)
        {
            throw new ConflictException("This invite link has already been used.");
        }

        if (inviteEntity.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new ConflictException("This invite link has expired.");
        }

        var community = await communityRepository.GetByIdAsync(inviteEntity.CommunityId, cancellationToken);
        if (community is null)
        {
            throw new CommunityNotFoundException(inviteEntity.CommunityId);
        }

        if (community.CommunityType != CommunityType.Private)
        {
            throw new ConflictException("This invite link does not belong to a private community.");
        }

        await communityMembershipEligibilityFacade.HandleAsync(community.Id, userId, cancellationToken);

        var member = new CommunityMember
        {
            CommunityId = community.Id,
            UserId = userId,
            MemberType = MemberType.ClubMember,
            Status = CommunityMemberStatus.PendingApproval
        };

        var memberEntity = CommunityMemberDomainToEntityMapper.ToEntity(member);
        await communityMemberRepository.AddAsync(memberEntity, cancellationToken);

        inviteEntity.UsedAt = DateTimeOffset.UtcNow;
        inviteEntity.UsedByUserId = userId;
        inviteEntity.UsedByMemberId = memberEntity.Id;
        await communityInviteRepository.UpdateAsync(CommunityInviteDomainToEntityMapper.ToEntity(inviteEntity), cancellationToken);

        logger.LogInformation(
            "Private community join request created. CommunityId={CommunityId}, UserId={UserId}, MemberId={MemberId}",
            community.Id,
            userId,
            memberEntity.Id);

        return new CommunityInviteJoinResult(
            community.Id,
            community.CommunityName,
            memberEntity.Id,
            CommunityMemberStatus.PendingApproval);
    }
}
