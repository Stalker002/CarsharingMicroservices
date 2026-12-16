using Microsoft.AspNetCore.Mvc;
using Shared.Results;

namespace TelematicsService.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult FromResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return FromError(result.Error);
    }

    protected ActionResult FromResult(Result result)
    {
        return result.IsSuccess ? NoContent() : FromError(result.Error);
    }

    protected ActionResult FromCreatedResult<T>(Result<T> result, string? actionName = null, object? routeValues = null)
    {
        if (!result.IsSuccess)
        {
            return FromError(result.Error);
        }

        return actionName is null
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : CreatedAtAction(actionName, routeValues, result.Value);
    }

    private ActionResult FromError(Error error)
    {
        var body = new { error = error.Code, message = error.Message };

        if (error.Code == "TelematicsDevice.Disabled")
        {
            return StatusCode(StatusCodes.Status403Forbidden, body);
        }

        return error.Type switch
        {
            ErrorType.NotFound => NotFound(body),
            ErrorType.Validation => BadRequest(body),
            ErrorType.Conflict => Conflict(body),
            _ => StatusCode(StatusCodes.Status500InternalServerError, body)
        };
    }
}
