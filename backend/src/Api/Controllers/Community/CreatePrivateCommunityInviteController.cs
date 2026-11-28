using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Response;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class CreatePrivateCommunityInviteController : ControllerBase
{
    [Authorize]
    [HttpPost("{communityId:guid}/invite")]
    [ProducesResponseType(typeof(PrivateCommunityInviteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PrivateCommunityInviteResponse>> HandleAsync(
        [FromRoute] CreatePrivateCommunityInviteRequest request,
        [FromServices] ICreatePrivateCommunityInviteUseCase createPrivateCommunityInviteUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var response = await createPrivateCommunityInviteUseCase.HandleAsync(accountId, request.CommunityId, cancellationToken);
        return Ok(response);
    }
}
