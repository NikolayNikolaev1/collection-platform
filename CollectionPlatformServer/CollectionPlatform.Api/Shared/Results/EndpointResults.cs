namespace CollectionPlatform.Api.Shared.Results;

using Auth;

internal static class EndpointResults
{
    public static async Task<IResult> OkOrError<TRequest, TResponse>(
        TRequest request,
        Func<TRequest, CancellationToken, Task<Result<TResponse>>> handle,
        CancellationToken cancellationToken)
        where TRequest : notnull
    {
        var errors = RequestValidation.Validate(request);
        if (errors is not null) return TypedResults.ValidationProblem(errors);

        var result = await handle(request, cancellationToken);
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToHttpResult();
    }

    public static async Task<IResult> OkOrError<TResponse>(
        Func<CancellationToken, Task<Result<TResponse>>> handle,
        CancellationToken cancellationToken)
    {
        var result = await handle(cancellationToken);
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToHttpResult();
    }

    public static async Task<IResult> NoContentOrError<TRequest>(
        TRequest request,
        Func<TRequest, CancellationToken, Task<Result>> handle,
        CancellationToken cancellationToken)
        where TRequest : notnull
    {
        var errors = RequestValidation.Validate(request);
        if (errors is not null) return TypedResults.ValidationProblem(errors);

        var result = await handle(request, cancellationToken);
        return result.IsSuccess ? TypedResults.NoContent() : result.ToHttpResult();
    }

    public static async Task<IResult> NoContentOrError(
         Func<CancellationToken, Task<Result>> handle,
         CancellationToken cancellationToken)
    {
        var result = await handle(cancellationToken);
        return result.IsSuccess ? TypedResults.NoContent() : result.ToHttpResult();
    }
}
