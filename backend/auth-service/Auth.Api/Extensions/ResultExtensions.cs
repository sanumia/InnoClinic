using Auth.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result) =>
        result.IsSuccess ? new NoContentResult() : result.Error.ToProblem();

    public static IActionResult ToActionResult<T>(this Result<T> result) =>
        result.IsSuccess ? new OkObjectResult(result.Value) : result.Error.ToProblem();

    public static IActionResult ToProblem(this Error error)
    {
        var status = error.Code switch
        {
            "Auth.InvalidCredentials" or "Auth.InvalidRefreshToken" => StatusCodes.Status401Unauthorized,
            "Access.Forbidden" => StatusCodes.Status403Forbidden,
            "Auth.EmailAlreadyExists" or "User.EmailAlreadyExists" or "Role.NameAlreadyExists" or "Permission.NameAlreadyExists" or "Role.InUse" or "Permission.InUse" => StatusCodes.Status409Conflict,
            "User.NotFound" or "User.RoleNotFound" or "Role.NotFound" or "Permission.NotFound" or "RefreshToken.NotFound" => StatusCodes.Status404NotFound,
            "Email.SendFailed" => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status400BadRequest
        };

        return new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = error.Code,
            Detail = error.Message
        })
        {
            StatusCode = status
        };
    }
}
