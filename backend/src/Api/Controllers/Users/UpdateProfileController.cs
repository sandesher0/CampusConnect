using Api.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Users.Domain;
using Modules.Users.Ports;

namespace Api.Controllers.Users;

[ApiController]
[Route("api/user")]
public class UpdateProfileController : ControllerBase
{
    [Authorize]
    [HttpPut("profile")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HandleAsync(
        [FromServices] IUpdateProfileFacade updateProfileFacade,
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var accountId))
        {
            throw new UnauthorizedAccessException();
        }

        var profile = new UpdateProfile
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Major = request.Major,
            Bio = request.Bio,
            Interests = request.Interests,
            CompleteOnboarding = request.CompleteOnboarding
        };

        await updateProfileFacade.HandleAsync(accountId, profile, cancellationToken);

        return NoContent();
    }
}
