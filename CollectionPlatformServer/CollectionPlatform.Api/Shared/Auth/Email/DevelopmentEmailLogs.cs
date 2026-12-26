namespace CollectionPlatform.Api.Shared.Auth.Email;

internal static partial class DevelopmentEmailLogs
{
    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Password reset email sent to {Email}.")]
    public static partial void PasswordResetEmailSent(this ILogger logger, string email);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Error, Message = "Failed to send password reset email to {Email}.")]
    public static partial void PasswordResetEmailFailed(this ILogger logger, Exception exception, string email);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Information, Message = "Welcome email sent to {Email}.")]
    public static partial void WelcomeEmailSent(this ILogger logger, string email);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Error, Message = "Failed to send welcome email to {Email}.")]
    public static partial void WelcomeEmailFailed(this ILogger logger, Exception exception, string email);
}
