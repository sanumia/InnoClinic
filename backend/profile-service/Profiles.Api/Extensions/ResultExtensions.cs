using Microsoft.AspNetCore.Mvc;
using Profiles.Application.Common;

namespace Profiles.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            return new NoContentResult();

        return MapError(result.Error!);
    }

    public static IActionResult ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        return MapError(result.Error!);
    }

    private static IActionResult MapError(Error error) => new ObjectResult(new ProblemDetails
    {
        Title = error.Code,
        Detail = error.Message,
        Status = (int)error.Type
    })
    {
        StatusCode = (int)error.Type
    };
}
