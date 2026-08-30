using MachineLearning.Api.Domain.Common;

namespace MachineLearning.Api.Shared.Extensions;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result) =>
        result.IsSuccess ? Results.NoContent() : ToProblem(result.Error);

    public static IResult ToHttpResult<TValue>(this Result<TValue> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : ToProblem(result.Error);

    private static IResult ToProblem(Error error) =>
        Results.Problem(
            statusCode: ToStatusCode(error.Type),
            title: ToTitle(error.Type),
            detail: error.Description,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });

    private static int ToStatusCode(ErrorType type) => type switch
    {
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status400BadRequest
    };

    private static string ToTitle(ErrorType type) => type switch
    {
        ErrorType.Validation => "Validation failed.",
        ErrorType.Unauthorized => "Authentication required.",
        ErrorType.Forbidden => "Access denied.",
        ErrorType.NotFound => "Resource not found.",
        ErrorType.Conflict => "Request conflicts with the current state.",
        _ => "The request could not be completed."
    };
}
