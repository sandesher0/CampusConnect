using Application.Ports;
using Modules.Auth.Ports;
using Modules.Communities.Ports;
using SharedKernel.Exceptions;

namespace Application.UseCase;

public class CreateCommunityPostUseCase : ICreateCommunityPostUseCase
{
    private readonly IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade;
    private readonly ICreateCommunityPostFacade createCommunityPostFacade;

    public CreateCommunityPostUseCase(
        IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        ICreateCommunityPostFacade createCommunityPostFacade)
    {
        this.getUserIdByAccountIdFacade = getUserIdByAccountIdFacade;
        this.createCommunityPostFacade = createCommunityPostFacade;
    }

    public async Task HandleAsync(
        Guid accountId,
        Guid communityId,
        string content,
        CancellationToken cancellationToken)
    {
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);
        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        await createCommunityPostFacade.HandleAsync(
            communityId,
            userId.Value,
            content,
            cancellationToken);
    }
}
