using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Constants;
using SharedKernel.Response;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class GetCommunityEventsController : ControllerBase
{
    [Authorize]
    [HttpGet("{communityId:guid}/events")]
    [ProducesResponseType(typeof(PagedResult<EventSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<EventSummaryResponse>>> HandleAsync(
        [FromRoute] Guid communityId,
        [FromServices] IGetCommunityEventsUseCase getCommunityEventsUseCase,
        [FromQuery] PageRequest pagination,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var response = await getCommunityEventsUseCase.HandleAsync(
            accountId,
            communityId,
            pagination,
            cancellationToken);

        return Ok(response);
    }
}
