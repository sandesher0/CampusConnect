using Api.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Auth.Ports;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using SharedKernel.Exceptions;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class CreateCommunityController : ControllerBase
{
    [Authorize]
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> HandleAsync(
        [FromServices] ICreateCommunityFacade createCommunityFacade,
        [FromServices] IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        CreateCommunityRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }
        var userId = await getUserIdByAccountIdFacade.HandleAsync(accountId, cancellationToken);

        if (userId is null)
        {
            throw new AccountNotFoundException(accountId);
        }

        var community = new Community
        {
            CommunityName = request.CommunityName,
            CommunityType = request.CommunityType,
            CreatedBy = userId.Value
        };
        await createCommunityFacade.HandleAsync(community, cancellationToken);
        return Ok();
    }

}