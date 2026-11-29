using Microsoft.Extensions.Logging;
using Modules.Users.Domain;
using Modules.Users.Ports;
using SharedKernel.Exceptions;
using SharedKernel.Interfaces;

namespace Application.Facades;

public class UpdateProfileFacade : IUpdateProfileFacade
{
    private readonly IUserProfileRepository userProfileRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<UpdateProfileFacade> logger;

    public UpdateProfileFacade(
        IUserProfileRepository userProfileRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<UpdateProfileFacade> logger)
    {
        this.userProfileRepository = userProfileRepository;
        this.unitOfWork = unitOfWork;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task HandleAsync(Guid accountId, UpdateProfile profile, CancellationToken cancellationToken)
    {
        var user = await userProfileRepository.GetByAccountIdAsync(accountId, cancellationToken);

        if (user is null)
        {
            logger.LogWarning("Profile update failed because account {AccountId} was not found", accountId);
            throw new AccountNotFoundException(accountId);
        }

        user.FirstName = profile.FirstName.Trim();
        user.LastName = profile.LastName.Trim();
        user.Major = NormalizeOptional(profile.Major);
        user.Bio = NormalizeOptional(profile.Bio);

        if (profile.Interests is not null)
        {
            user.Interests = profile.Interests
                .Select(interest => interest.Trim())
                .Where(interest => interest.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        var now = timeProvider.GetUtcNow();
        if (profile.CompleteOnboarding is true && user.OnboardingCompletedAt is null)
        {
            user.OnboardingCompletedAt = now;
        }

        user.UpdatedAt = now;

        await userProfileRepository.UpdateAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Profile updated for account {AccountId}", accountId);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
