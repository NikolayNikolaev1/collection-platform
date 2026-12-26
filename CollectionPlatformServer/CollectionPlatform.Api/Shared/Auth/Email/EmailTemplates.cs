namespace CollectionPlatform.Api.Shared.Auth.Email;

internal static class EmailTemplates
{
    public const string PasswordResetSubject = "Collection Platform - Password Reset";
    public const string PasswordResetUrl = "{0}/reset-password?email={1}&token={2}";
    public const string PasswordResetBody =
        "Use this link to reset your Collection Platform password:{0}{1}{0}{0}If you did not request a password reset, you can ignore this email.";

    public const string WelcomeSubject = "Collection Platform - Welcome";
    public const string WelcomeBody =
        "Welcome to Collection Platform.{0}{0}Your account is ready. You can sign in with this email address.";
}
