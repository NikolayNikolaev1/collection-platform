namespace CollectionPlatform.Api.Shared.Results;

public sealed record Error(
    string Code,
    string Message,
    ErrorType Type,
    IReadOnlyDictionary<string, string[]>? ValidationErrors = null)
{
    public string Title { get; init; } = Type switch
    {
        ErrorType.Validation => ErrorMessages.ValidationTitle,
        ErrorType.Unauthorized => ErrorMessages.Unauthorized,
        ErrorType.Forbidden => ErrorMessages.Forbidden,
        ErrorType.Conflict => ErrorMessages.ConflictTitle,
        ErrorType.NotFound => ErrorMessages.NotFoundTitle,
        _ => ErrorMessages.FailureTitle
    };

    public static Error Failure(string message) =>
        new("failure", message, ErrorType.Failure);

    public static Error Validation(IReadOnlyDictionary<string, string[]> errors) =>
        new("validation", ErrorMessages.ValidationTitle, ErrorType.Validation, errors);

    public static Error Unauthorized(string message = ErrorMessages.Unauthorized) =>
        new("unauthorized", message, ErrorType.Unauthorized);

    public static Error Forbidden(string message = ErrorMessages.Forbidden) =>
        new("forbidden", message, ErrorType.Forbidden);

    public static Error Conflict(string message) =>
        new("conflict", message, ErrorType.Conflict);

    public static Error NotFound(string message) =>
        new("not_found", message, ErrorType.NotFound);
}
