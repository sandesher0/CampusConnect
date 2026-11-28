using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class ApprovePrivateCommunityMemberController : ControllerBase
{
    [Authorize]
    [HttpPost("{communityId:guid}/members/{memberId:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> HandleAsync(
        [FromRoute] ApprovePrivateCommunityMemberRequest request,
        [FromServices] IApprovePrivateCommunityMemberUseCase approvePrivateCommunityMemberUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        await approvePrivateCommunityMemberUseCase.HandleAsync(accountId, request.CommunityId, request.MemberId, cancellationToken);
        return Ok();
    }
}
