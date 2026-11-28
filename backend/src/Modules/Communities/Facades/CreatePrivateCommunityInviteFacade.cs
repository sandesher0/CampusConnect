using Microsoft.Extensions.Logging;
using Modules.Communities.Domain;
using Modules.Communities.Mapper.ToEntities;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Modules.Communities.Facades;

public class CreatePrivateCommunityInviteFacade : ICreatePrivateCommunityInviteFacade
{
    private readonly ICommunityRepository communityRepository;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ICommunityInviteRepository communityInviteRepository;
    private readonly ILogger<CreatePrivateCommunityInviteFacade> logger;

    public CreatePrivateCommunityInviteFacade(
        ICommunityRepository communityRepository,
        ICommunityMemberRepository communityMemberRepository,
        ICommunityInviteRepository communityInviteRepository,
        ILogger<CreatePrivateCommunityInviteFacade> logger)
    {
        this.communityRepository = communityRepository;
        this.communityMemberRepository = communityMemberRepository;
        this.communityInviteRepository = communityInviteRepository;
        this.logger = logger;
    }

    public async Task<PrivateCommunityInviteResponse> HandleAsync(Guid communityId, Guid userId, CancellationToken cancellationToken)
    {
        var community = await communityRepository.GetByIdAsync(communityId, cancellationToken);
        if (community is null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        if (community.CommunityType != CommunityType.Private)
        {
            throw new ConflictException("Invite links can only be created for private communities.");
        }

        var member = await communityMemberRepository.GetByCommunityIdAndUserId(communityId, userId, cancellationToken);
        if (member is null || member.MemberType != MemberType.ClubOfficer)
        {
            throw new ForbiddenException("Only community admins can create invite links.");
        }

        var inviteToken = Guid.CreateVersion7().ToString("N");
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddDays(7);

        var invite = new CommunityInvite
        {
            CommunityId = communityId,
            CreatedBy = userId,
            Token = inviteToken,
            CreatedAt = now,
            ExpiresAt = expiresAt
        };
        var communityInviteEntity = CommunityInviteDomainToEntityMapper.ToEntity(invite);
        await communityInviteRepository.AddAsync(communityInviteEntity, cancellationToken);

        logger.LogInformation(
            "Private invite created. CommunityId={CommunityId}, CreatedBy={UserId}",
            communityId,
            userId);

        return new PrivateCommunityInviteResponse
        {
            CommunityId = communityId,
            InviteToken = inviteToken,
            InvitePath = $"/join/community/private/{inviteToken}",
            CreatedAt = now,
            ExpiresAt = expiresAt
        };
    }
}
