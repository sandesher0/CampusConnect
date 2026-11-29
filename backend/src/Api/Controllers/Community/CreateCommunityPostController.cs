using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class CreateCommunityPostController : ControllerBase
{
    [Authorize]
    [HttpPost("{communityId:guid}/posts")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync(
        [FromRoute] Guid communityId,
        [FromBody] CreateCommunityPostRequest request,
        [FromServices] ICreateCommunityPostUseCase createCommunityPostUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        await createCommunityPostUseCase.HandleAsync(
            accountId,
            communityId,
            request.Content,
            cancellationToken);

        return NoContent();
    }
}
