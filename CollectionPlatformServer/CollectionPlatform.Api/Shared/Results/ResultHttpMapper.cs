namespace CollectionPlatform.Api.Shared.Results;

using Microsoft.AspNetCore.Http.HttpResults;

internal static class ResultHttpMapper
{
    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess) throw new InvalidOperationException("Successful results should be mapped by the endpoint.");

        return result.Error?.Type switch
        {
            ErrorType.Validation => result.ToValidationProblem(),
            ErrorType.Unauthorized => TypedResults.Unauthorized(),
            ErrorType.Forbidden => result.ToProblem(StatusCodes.Status403Forbidden),
            ErrorType.Conflict => result.ToProblem(StatusCodes.Status409Conflict),
            ErrorType.NotFound => result.ToProblem(StatusCodes.Status404NotFound),
            _ => throw new InvalidOperationException(result.Error?.Message ?? "Unexpected failure.")
        };
    }

    public static ValidationProblem ToValidationProblem(this Result result) =>
        TypedResults.ValidationProblem(
            ToValidationDictionary(result.Error),
            title: result.Error?.Title);

    private static ProblemHttpResult ToProblem(this Result result, int statusCode) =>
        TypedResults.Problem(
            title: result.Error?.Title,
            detail: result.Error?.Message,
            statusCode: statusCode);

    private static Dictionary<string, string[]> ToValidationDictionary(Error? error)
    {
        if (error?.ValidationErrors is null)
        {
            return new Dictionary<string, string[]>
            {
                [string.Empty] = [error?.Message ?? ErrorMessages.InvalidValue]
            };
        }

        return error.ValidationErrors.ToDictionary(pair => pair.Key, pair => pair.Value);
    }
}
