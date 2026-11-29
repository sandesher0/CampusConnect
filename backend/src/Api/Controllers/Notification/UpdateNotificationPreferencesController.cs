using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Notifications.Domain;

namespace Api.Controllers.Notification;

[ApiController]
[Route("api/notifications")]
public class UpdateNotificationPreferencesController : ControllerBase
{
    [Authorize]
    [HttpPut("preferences")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> HandleAsync(
        [FromServices] IUpdateNotificationPreferencesUseCase updateNotificationPreferencesUseCase,
        [FromBody] UpdateNotificationPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var updates = request.Preferences
            .Select(preference => new NotificationPreferenceUpdate(preference.Type, preference.IsEnabled))
            .ToList();

        await updateNotificationPreferencesUseCase.HandleAsync(accountId, updates, cancellationToken);

        return NoContent();
    }
}
