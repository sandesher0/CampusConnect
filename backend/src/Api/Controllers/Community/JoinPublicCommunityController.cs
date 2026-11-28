using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class JoinPublicCommunityController : ControllerBase
{
    [Authorize]
    [HttpPost("{communityId:guid}/join")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> HandleAsync(
        [FromRoute] JoinPublicCommunityRequest request,
        [FromServices] IJoinPublicCommunityUseCase joinPublicCommunityUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }
        await joinPublicCommunityUseCase.HandleAsync(accountId, request.CommunityId, cancellationToken);
        return Ok();
    }
}