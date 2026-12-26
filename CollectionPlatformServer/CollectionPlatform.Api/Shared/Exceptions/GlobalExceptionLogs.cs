namespace CollectionPlatform.Api.Shared.Exceptions;

internal static partial class GlobalExceptionLogs
{
    [LoggerMessage(EventId = 1001, Level = LogLevel.Error, Message = "An unexpected error occurred while processing the request.")]
    public static partial void UnexpectedError(this ILogger logger, Exception exception);
}
