using Microsoft.AspNetCore.Diagnostics;
using SharedKernel.Exceptions;

namespace API.ExceptionHandlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        this.logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "An exception occurred: {Message}",
            exception.Message);

        if (exception is AccountAlreadyExistsException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

            await Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Account Already Exists",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is UsernameAlreadyTakenException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

            await Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Username Already Taken",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is InvalidCredentialsException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;

            await Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid Credentials",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is AccountNotFoundException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Account Not Found",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is UnauthorizedAccessException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;

            await Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Unauthorized",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is PlanLimitExceededException planLimitEx)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;

            await Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Plan Limit Reached",
                detail: planLimitEx.Message,
                extensions: new Dictionary<string, object?>
                {
                    { "code", "plan_limit_reached" },
                    { "limitKey", planLimitEx.LimitKey },
                    { "limit", planLimitEx.Limit }
                }
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is ForbiddenException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;

            var extensions = new Dictionary<string, object?>();

            if (exception is CommunityMembershipRequiredException communityMembershipRequiredException)
            {
                extensions["code"] = "community_membership_required";
                extensions["communityId"] = communityMembershipRequiredException.CommunityId;
                extensions["canJoinCommunityDirectly"] = exception.Data["canJoinCommunityDirectly"];
                extensions["requiresInviteToJoinCommunity"] = exception.Data["requiresInviteToJoinCommunity"];
            }

            await Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Forbidden",
                detail: exception.Message,
                extensions: extensions.Count == 0 ? null : extensions
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is ConflictException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

            await Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Conflict",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is CommunityNotFoundException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Community Not Found",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is ReservationNotFoundException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Reservation Not Found",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is EventNotFoundException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Event Not Found",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is InvalidInviteException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Invite Not Found",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is NotificationNotFoundException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Notification Not Found",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        if (exception is NotificationPreferenceNotAllowedException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            await Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid Notification Preference",
                detail: exception.Message
            ).ExecuteAsync(httpContext);

            return true;
        }

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Internal Server Error",
            detail: "An unexpected error occurred."
        ).ExecuteAsync(httpContext);

        return true;
    }
}
