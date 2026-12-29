namespace CollectionPlatform.Api.Features.Account;

public static class AccountRoutes
{
    public const string Prefix = "/api/account";
    public const string Get = Prefix;
    public const string Update = Prefix;
    public const string Password = Prefix + "/password";
    public const string Email = Prefix + "/email";
    public const string EmailConfirm = Prefix + "/email/confirm";
    public const string Invitations = Prefix + "/invitations";
}
