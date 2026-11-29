using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Response;

namespace Api.Controllers.Notification;

[ApiController]
[Route("api/notifications")]
public class GetNotificationPreferencesController : ControllerBase
{
    [Authorize]
    [HttpGet("preferences")]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationPreferenceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<NotificationPreferenceResponse>>> HandleAsync(
        [FromServices] IGetNotificationPreferencesUseCase getNotificationPreferencesUseCase,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var preferences = await getNotificationPreferencesUseCase.HandleAsync(
            accountId,
            cancellationToken);

        return Ok(preferences);
    }
}
