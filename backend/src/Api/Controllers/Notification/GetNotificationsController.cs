using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Constants;
using SharedKernel.Response;

namespace Api.Controllers.Notification;

[ApiController]
[Route("api/notifications")]
public class GetNotificationsController : ControllerBase
{
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<NotificationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<NotificationResponse>>> HandleAsync(
        [FromServices] IGetNotificationsUseCase getNotificationsUseCase,
        [FromQuery] GetNotificationsRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var page = new PageRequest
        {
            Page = request.Page,
            PageSize = request.PageSize
        };

        var notifications = await getNotificationsUseCase.HandleAsync(
            accountId,
            request.UnreadOnly,
            page,
            cancellationToken);

        return Ok(notifications);
    }
}
