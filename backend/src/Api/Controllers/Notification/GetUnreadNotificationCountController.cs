using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Response;

namespace Api.Controllers.Notification;

[ApiController]
[Route("api/notifications")]
public class GetUnreadNotificationCountController : ControllerBase
{
    [Authorize]
    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(UnreadNotificationCountResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UnreadNotificationCountResponse>> HandleAsync(
        [FromServices] IGetUnreadNotificationCountUseCase getUnreadNotificationCountUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var response = await getUnreadNotificationCountUseCase.HandleAsync(
            accountId,
            cancellationToken);

        return Ok(response);
    }
}
