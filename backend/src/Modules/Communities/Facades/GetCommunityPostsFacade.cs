using Microsoft.Extensions.Logging;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;
using SharedKernel.Response;

namespace Modules.Communities.Facades;

public class GetCommunityPostsFacade : IGetCommunityPostsFacade
{
    private readonly ICommunityRepository communityRepository;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ICommunityPostRepository communityPostRepository;
    private readonly ILogger<GetCommunityPostsFacade> logger;

    public GetCommunityPostsFacade(
        ICommunityRepository communityRepository,
        ICommunityMemberRepository communityMemberRepository,
        ICommunityPostRepository communityPostRepository,
        ILogger<GetCommunityPostsFacade> logger)
    {
        this.communityRepository = communityRepository;
        this.communityMemberRepository = communityMemberRepository;
        this.communityPostRepository = communityPostRepository;
        this.logger = logger;
    }

    public async Task<PagedResult<CommunityPostResponse>> HandleAsync(
        Guid communityId,
        Guid userId,
        PageRequest page,
        CancellationToken cancellationToken)
    {
        var community = await communityRepository.GetByIdAsync(communityId, cancellationToken);
        if (community is null)
        {
            throw new CommunityNotFoundException(communityId);
        }

        var membership = await communityMemberRepository
            .GetByCommunityIdAndUserId(communityId, userId, cancellationToken);

        if (membership is null)
        {
            throw new ForbiddenException("You must be a member of this community to view announcements.");
        }

        var posts = await communityPostRepository
            .GetByCommunityIdAsync(communityId, page, cancellationToken);

        logger.LogInformation(
            "Retrieved {PostCount} community posts. CommunityId={CommunityId}",
            posts.totalCount,
            communityId);

        return posts.Map(post => new CommunityPostResponse
        {
            Id = post.Id,
            CommunityId = post.CommunityId,
            Author = new CommunityPostAuthorResponse(
                post.AuthorUser.Id,
                post.AuthorUser.FirstName,
                post.AuthorUser.LastName,
                post.AuthorUser.ProfileImageUrl),
            Content = post.Content,
            CreatedAt = post.CreatedAt
        });
    }
}
