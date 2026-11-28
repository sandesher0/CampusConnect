using Api.Requests;
using Application.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Response;

namespace Api.Controllers.Event;

[ApiController]
[Route("api/event")]
public class GetEventController : ControllerBase
{
    [HttpGet("{eventId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(EventDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventDetailResponse>> HandleAsync(
        [FromServices] IGetEventDetailsUseCase getEventDetailsUseCase,
        [FromRoute] GetEventRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var eventResponse = await getEventDetailsUseCase.HandleAsync(accountId, request.EventId, cancellationToken);
        return Ok(eventResponse);
    }
}
