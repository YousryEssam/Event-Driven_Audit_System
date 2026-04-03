namespace EventDrivenAuditSystem.WebApi.Common.Results;

public static class ResultExtensions
{
    public static IActionResult ToActionResult(this Result result, ControllerBase controller, Func<IActionResult> onSuccess)
    {
        if (result.IsSuccess)
        {
            return onSuccess();
        }

        return MapFailure(result.Error, controller);
    }

    public static IActionResult ToActionResult<T>(this Result<T> result, ControllerBase controller, Func<T, IActionResult> onSuccess)
    {
        if (result.IsSuccess)
        {
            return onSuccess(result.Value);
        }

        return MapFailure(result.Error, controller);
    }

    private static IActionResult MapFailure(Error? error, ControllerBase controller)
    {
        if (error is null)
        {
            return controller.Problem("Operation failed.");
        }

        return error.Type switch
        {
            ErrorType.Validation => controller.BadRequest(new { error = error.Message, code = error.Code }),
            ErrorType.NotFound => controller.NotFound(new { error = error.Message, code = error.Code }),
            ErrorType.Conflict => controller.Conflict(new { error = error.Message, code = error.Code }),
            _ => controller.Problem(title: error.Code, detail: error.Message)
        };
    }
}
