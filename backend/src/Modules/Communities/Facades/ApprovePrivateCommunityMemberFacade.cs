using Microsoft.Extensions.Logging;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;

namespace Modules.Communities.Facades;

public class ApprovePrivateCommunityMemberFacade : IApprovePrivateCommunityMemberFacade
{
    private readonly ICommunityRepository communityRepository;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ILogger<ApprovePrivateCommunityMemberFacade> logger;

    public ApprovePrivateCommunityMemberFacade(
        ICommunityRepository communityRepository,
        ICommunityMemberRepository communityMemberRepository,
        ILogger<ApprovePrivateCommunityMemberFacade> logger)
    {
        this.communityRepository = communityRepository;
        this.communityMemberRepository = communityMemberRepository;
        this.logger = logger;
    }

    public async Task<ApprovedCommunityMember> HandleAsync(
        Guid communityId,
        Guid approverUserId,
        Guid memberId,
        CancellationToken cancellationToken)
    {
        var community = await communityRepository.GetByIdAsync(communityId, cancellationToken);
        if (community is null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        var approverMembership = await communityMemberRepository.GetByCommunityIdAndUserId(communityId, approverUserId, cancellationToken);
        if (approverMembership is null || approverMembership.MemberType != MemberType.ClubOfficer)
        {
            throw new ForbiddenException("Only community admins can approve private community members.");
        }

        var member = await communityMemberRepository.GetByIdAsync(memberId, cancellationToken);
        if (member is null || member.CommunityId != communityId || member.DeletedAt is not null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        if (member.Status != CommunityMemberStatus.PendingApproval)
        {
            throw new ConflictException("Only pending members can be approved.");
        }

        member.Status = CommunityMemberStatus.Active;
        member.ApprovedAt = DateTimeOffset.UtcNow;
        member.ApprovedByUserId = approverUserId;

        await communityMemberRepository.UpdateAsync(member, cancellationToken);

        logger.LogInformation(
            "Private community member approved. CommunityId={CommunityId}, MemberId={MemberId}, ApprovedBy={ApprovedBy}",
            communityId,
            memberId,
            approverUserId);

        return new ApprovedCommunityMember(
            member.UserId,
            communityId,
            community.CommunityName);
    }
}
