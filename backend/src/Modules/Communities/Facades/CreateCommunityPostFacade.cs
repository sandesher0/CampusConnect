using Microsoft.Extensions.Logging;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Entities;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Modules.Communities.Facades;

public class CreateCommunityPostFacade : ICreateCommunityPostFacade
{
    private readonly ICommunityRepository communityRepository;
    private readonly ICommunityMemberRepository communityMemberRepository;
    private readonly ICommunityPostRepository communityPostRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<CreateCommunityPostFacade> logger;

    public CreateCommunityPostFacade(
        ICommunityRepository communityRepository,
        ICommunityMemberRepository communityMemberRepository,
        ICommunityPostRepository communityPostRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<CreateCommunityPostFacade> logger)
    {
        this.communityRepository = communityRepository;
        this.communityMemberRepository = communityMemberRepository;
        this.communityPostRepository = communityPostRepository;
        this.unitOfWork = unitOfWork;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(
        Guid communityId,
        Guid userId,
        string content,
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
            throw new ForbiddenException("You must be a member of this community to post announcements.");
        }

        if (membership.MemberType != MemberType.ClubOfficer)
        {
            throw new ForbiddenException("Only club officers can post announcements.");
        }

        var post = new CommunityPostEntity
        {
            Id = Guid.CreateVersion7(),
            CommunityId = communityId,
            AuthorUserId = userId,
            Content = content.Trim(),
            CreatedAt = timeProvider.GetUtcNow()
        };

        await communityPostRepository.AddAsync(post, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Community post created. CommunityId={CommunityId}, PostId={PostId}, AuthorUserId={AuthorUserId}",
            communityId,
            post.Id,
            userId);
    }
}
