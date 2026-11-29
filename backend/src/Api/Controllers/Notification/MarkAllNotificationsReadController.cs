using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Notification;

[ApiController]
[Route("api/notifications")]
public class MarkAllNotificationsReadController : ControllerBase
{
    [Authorize]
    [HttpPost("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> HandleAsync(
        [FromServices] IMarkAllNotificationsReadUseCase markAllNotificationsReadUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        await markAllNotificationsReadUseCase.HandleAsync(accountId, cancellationToken);

        return NoContent();
    }
}
