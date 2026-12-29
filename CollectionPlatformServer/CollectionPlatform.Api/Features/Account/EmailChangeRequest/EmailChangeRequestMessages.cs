namespace CollectionPlatform.Api.Features.Account.EmailChangeRequest;

internal static class EmailChangeRequestMessages
{
    public const string EmailAlreadyInUse = "This email is already in use.";
    public const string EmailUnchanged = "The new email must be different from the current email.";
    public const string CurrentPasswordRequired = "Current password is required.";
    public const string CurrentPasswordInvalid = "Current password is incorrect.";
}
