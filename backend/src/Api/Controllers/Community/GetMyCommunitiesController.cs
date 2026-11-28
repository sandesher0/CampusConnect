using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Auth.Ports;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using SharedKernel.Constants;
using SharedKernel.Exceptions;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class GetMyCommunityController : ControllerBase
{
    [Authorize]
    [HttpGet("mine")]
    [ProducesResponseType(typeof(PagedResult<Community>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<Community>>> HandleAsync(
        [FromServices] IGetMyCommunitiesFacade getMyCommunitiesFacade,
        [FromServices] IGetUserIdByAccountIdFacade getUserIdByAccountIdFacade,
        [FromQuery] PageRequest pagination,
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

        var myCommunities = await getMyCommunitiesFacade.HandleAsync(userId.Value, pagination, cancellationToken);
        return Ok(myCommunities);
    }
}