using Api.Requests;
using Application.Ports;
using Communities.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Constants;
using SharedKernel.Response;

namespace Api.Controllers.Communities;

[ApiController]
[Route("api/community")]
public class GetCommunityById : ControllerBase
{
    [Authorize]
    [HttpGet("{communityId:guid}")]
    [ProducesResponseType(typeof(CommunityDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CommunityDetailResponse>> HandleAsync(
        [FromRoute] GetCommunityRequest request,
        [FromServices] IGetCommunityDetailsUseCase getCommunityDetailsUseCase,
        [FromQuery] PageRequest pagination,
        [FromQuery] PageRequest page,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var response = await getCommunityDetailsUseCase.HandleAsync(
            accountId,
            request.CommunityId,
            pagination,
            cancellationToken);

        return Ok(response);
    }
}
