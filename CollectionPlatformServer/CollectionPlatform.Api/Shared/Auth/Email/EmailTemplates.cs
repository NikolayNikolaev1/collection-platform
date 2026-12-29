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

    public const string EmailChangeSubject = "Collection Platform - Confirm Email Change";
    public const string EmailChangeUrl = "{0}/confirm-email-change?email={1}&token={2}";
    public const string EmailChangeBody =
        "Use this link to confirm your new Collection Platform email address:{0}{1}{0}{0}If you did not request an email change, you can ignore this email.";

    public const string TenantInviteSubject = "Collection Platform - Tenant Invitation";
    public const string TenantInviteBody =
        "You have been invited to join the tenant \"{1}\" on Collection Platform.{0}{0}Sign in to accept or decline the invitation.";
}
