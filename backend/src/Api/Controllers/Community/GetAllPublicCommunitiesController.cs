using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Communities.Domain;
using Modules.Communities.Ports;
using SharedKernel.Constants;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/communities")]
public class GetAllPublicCommunitiesController : ControllerBase
{
    [Authorize]
    [HttpGet("all")]
    [ProducesResponseType(typeof(PagedResult<Community>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<Community>>> HandleAsync(
        [FromServices] IGetAllPublicCommunitiesFacade getAllPublicCommunitiesFacade,
        [FromQuery] PageRequest pagination,
        CancellationToken cancellationToken)
    {
        var communities = await getAllPublicCommunitiesFacade
            .HandleAsync(pagination, cancellationToken);

        return Ok(communities);
    }
}
