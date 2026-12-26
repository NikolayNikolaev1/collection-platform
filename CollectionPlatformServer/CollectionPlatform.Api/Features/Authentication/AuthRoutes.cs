namespace CollectionPlatform.Api.Features.Authentication;

public static class AuthRoutes
{
    public const string Prefix = "/api/auth";
    public const string Register = Prefix + "/register";
    public const string Login = Prefix + "/login";
    public const string GoogleLogin = Prefix + "/google";
    public const string Refresh = Prefix + "/refresh";
    public const string Logout = Prefix + "/logout";
    public const string PasswordForgot = Prefix + "/password/forgot";
    public const string PasswordReset = Prefix + "/password/reset";
}
