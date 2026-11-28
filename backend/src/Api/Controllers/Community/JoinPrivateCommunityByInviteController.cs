using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class JoinPrivateCommunityByInviteController : ControllerBase
{
    [Authorize]
    [HttpPost("invite/{inviteToken}/join")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> HandleAsync(
        [FromRoute] JoinPrivateCommunityByInviteRequest request,
        [FromServices] IJoinPrivateCommunityByInviteUseCase joinPrivateCommunityByInviteUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        await joinPrivateCommunityByInviteUseCase.HandleAsync(accountId, request.InviteToken, cancellationToken);
        return Ok();
    }
}
