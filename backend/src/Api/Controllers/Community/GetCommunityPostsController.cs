using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Constants;
using SharedKernel.Response;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class GetCommunityPostsController : ControllerBase
{
    [Authorize]
    [HttpGet("{communityId:guid}/posts")]
    [ProducesResponseType(typeof(PagedResult<CommunityPostResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<CommunityPostResponse>>> HandleAsync(
        [FromRoute] Guid communityId,
        [FromQuery] PageRequest page,
        [FromServices] IGetCommunityPostsUseCase getCommunityPostsUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var posts = await getCommunityPostsUseCase.HandleAsync(
            accountId,
            communityId,
            page,
            cancellationToken);

        return Ok(posts);
    }
}
