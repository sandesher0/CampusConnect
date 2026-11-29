using Api.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Events.Domain;
using Modules.Events.Ports;
using SharedKernel.Constants;
using SharedKernel.Response;

namespace Api.Controllers.Event;

[ApiController]
[Route("api/event")]
public class GetAllPublicEventController : ControllerBase
{
    [Authorize]
    [HttpGet("all")]
    [ProducesResponseType(typeof(PagedResult<EventSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<EventSummaryResponse>>> HandleAsync(
        [FromServices] IGetAllPublicEventFacade getAllPublicEventFacade,
        [FromQuery] GetAllPublicEventRequest request,
        CancellationToken cancellationToken)
    {
        var page = new PageRequest { Page = request.Page, PageSize = request.PageSize };
        var filter = new GetAllPublicEventFilter(request.Category, request.FromDate, request.ToDate);
        var response = await getAllPublicEventFacade.HandleAsync(page, filter, cancellationToken);
        return Ok(response);
    }
}