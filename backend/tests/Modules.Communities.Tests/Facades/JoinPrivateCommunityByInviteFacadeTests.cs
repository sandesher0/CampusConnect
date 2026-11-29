namespace Modules.Communities.Tests.Facades;

using Microsoft.Extensions.Logging.Abstractions;
using Modules.Communities.Domain;
using Modules.Communities.Facades;
using Modules.Communities.Ports;
using Modules.Communities.Tests.TestData;
using NSubstitute;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using Shouldly;
using Xunit;

public class JoinPrivateCommunityByInviteFacadeTests
{
    private readonly ICommunityInviteRepository communityInviteRepository = Substitute.For<ICommunityInviteRepository>();
    private readonly ICommunityRepository communityRepository = Substitute.For<ICommunityRepository>();
    private readonly ICommunityMemberRepository communityMemberRepository = Substitute.For<ICommunityMemberRepository>();
    private readonly ICommunityMembershipEligibilityFacade communityMembershipEligibilityFacade = Substitute.For<ICommunityMembershipEligibilityFacade>();
    private readonly JoinPrivateCommunityByInviteFacade sut;

    public JoinPrivateCommunityByInviteFacadeTests()
    {
        sut = new JoinPrivateCommunityByInviteFacade(
            communityInviteRepository,
            communityRepository,
            communityMemberRepository,
            communityMembershipEligibilityFacade,
            NullLogger<JoinPrivateCommunityByInviteFacade>.Instance);
    }

    [Fact]
    public async Task HandleAsync_WhenInviteIsMissing_ThrowsInvalidInviteException()
    {
        var ct = new CancellationToken();
        communityInviteRepository.GetByTokenAsync("missing", ct).Returns((CommunityInvite?)null);

        await Should.ThrowAsync<InvalidInviteException>(() => sut.HandleAsync("missing", CommunityTestData.DefaultUserId, ct));
    }

    [Fact]
    public async Task HandleAsync_WhenInviteIsValid_CreatesPendingMemberAndMarksInviteUsed()
    {
        var inviteToken = "019b6d728f34430c9e2af6bc8b233c0f";
        var communityId = CommunityTestData.DefaultCommunityId;
        var userId = CommunityTestData.DefaultUserId;
        var ct = new CancellationToken();
        var invite = new CommunityInvite
        {
            Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
            CommunityId = communityId,
            CreatedBy = Guid.Parse("66666666-6666-6666-6666-666666666666"),
            Token = inviteToken,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(1)
        };

        communityInviteRepository.GetByTokenAsync(inviteToken, ct).Returns(invite);
        communityRepository.GetByIdAsync(communityId, ct).Returns(CommunityTestData.CreateCommunityEntity(id: communityId, type: CommunityType.Private));

        var result = await sut.HandleAsync(inviteToken, userId, ct);

        result.CommunityId.ShouldBe(communityId);
        result.Status.ShouldBe(CommunityMemberStatus.PendingApproval);
        await communityMembershipEligibilityFacade.Received(1).HandleAsync(communityId, userId, ct);
        await communityMemberRepository.Received(1).AddAsync(
            Arg.Is<CommunityMemberEntity>(m =>
                m.CommunityId == communityId &&
                m.UserId == userId &&
                m.Status == CommunityMemberStatus.PendingApproval),
            ct);
        await communityInviteRepository.Received(1).UpdateAsync(
            Arg.Is<CommunityInviteEntity>(i =>
                i.Id == invite.Id &&
                i.UsedByUserId == userId &&
                i.UsedAt != null),
            ct);
    }
}
