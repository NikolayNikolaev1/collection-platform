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

    [LoggerMessage(EventId = 2005, Level = LogLevel.Information, Message = "Email change confirmation sent to {Email}.")]
    public static partial void EmailChangeEmailSent(this ILogger logger, string email);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Error, Message = "Failed to send email change confirmation to {Email}.")]
    public static partial void EmailChangeEmailFailed(this ILogger logger, Exception exception, string email);

    [LoggerMessage(EventId = 2007, Level = LogLevel.Information, Message = "Tenant invite email sent to {Email}.")]
    public static partial void TenantInviteEmailSent(this ILogger logger, string email);

    [LoggerMessage(EventId = 2008, Level = LogLevel.Error, Message = "Failed to send tenant invite email to {Email}.")]
    public static partial void TenantInviteEmailFailed(this ILogger logger, Exception exception, string email);
}
