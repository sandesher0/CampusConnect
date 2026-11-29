using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Notification;

[ApiController]
[Route("api/notifications")]
public class MarkNotificationReadController : ControllerBase
{
    [Authorize]
    [HttpPost("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync(
        [FromServices] IMarkNotificationReadUseCase markNotificationReadUseCase,
        [FromRoute] NotificationIdRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        await markNotificationReadUseCase.HandleAsync(accountId, request.Id, cancellationToken);

        return NoContent();
    }
}
