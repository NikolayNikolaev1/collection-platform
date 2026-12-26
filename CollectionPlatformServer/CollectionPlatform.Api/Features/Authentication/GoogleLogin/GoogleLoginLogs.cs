namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

internal static partial class GoogleLoginLogs
{
    [LoggerMessage(EventId = 3001, Level = LogLevel.Warning, Message = "Google sign-in rejected because the ID token is invalid.")]
    public static partial void InvalidToken(this ILogger logger);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Warning, Message = "Google sign-in rejected because the email address is missing or unverified.")]
    public static partial void UnverifiedEmail(this ILogger logger);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Warning, Message = "Google sign-in rejected because the account is locked out.")]
    public static partial void AccountLockedOut(this ILogger logger);
}
