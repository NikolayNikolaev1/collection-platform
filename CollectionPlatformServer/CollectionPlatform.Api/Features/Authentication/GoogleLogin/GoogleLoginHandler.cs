namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

using CollectionPlatform.Api.Shared.Auth.Email;
using CollectionPlatform.Api.Shared.Auth.Session;
using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class GoogleLoginHandler(
    UserManager<User> userManager,
    IGoogleIdentityValidator googleIdentityValidator,
    AuthSessionService authSessionService,
    IEmailSender emailSender,
    ILogger<GoogleLoginHandler> logger) : IScopedService
{
    public const string LoginProvider = "Google";

    public async Task<Result<AuthTokensResponse>> HandleAsync(
        GoogleLoginRequest request,
        CancellationToken cancellationToken)
    {
        var identity = await googleIdentityValidator.ValidateAsync(request.IdToken, cancellationToken);
        if (identity is null)
        {
            logger.InvalidToken();
            return Error.Unauthorized();
        }

        var isValid = identity.EmailVerified && !string.IsNullOrWhiteSpace(identity.Email) && !string.IsNullOrWhiteSpace(identity.Subject);
        if (!isValid)
        {
            logger.UnverifiedEmail();
            return Error.Unauthorized();
        }

        var user = await userManager.FindByLoginAsync(LoginProvider, identity.Subject);
        if (user is null)
        {
            var (createdUser, created) = await FindOrCreateUserAsync(identity);
            if (createdUser is null) return Error.Unauthorized();

            var linkResult = await EnsureGoogleLoginLinkedAsync(createdUser, identity.Subject);
            if (linkResult.IsFailure) return linkResult.Error!;

            if (created) await emailSender.SendWelcomeAsync(identity.Email, cancellationToken);
            user = createdUser;
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            logger.AccountLockedOut();
            return Error.Unauthorized();
        }

        return await authSessionService.IssueAsync(user, cancellationToken);
    }

    private async Task<(User? User, bool Created)> FindOrCreateUserAsync(GoogleIdentity identity)
    {
        var existingUser = await userManager.FindByEmailAsync(identity.Email);
        if (existingUser is not null) return (existingUser, false);

        var user = new User
        {
            UserName = identity.Email,
            Email = identity.Email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user);
        if (createResult.Succeeded) return (user, true);

        return (await userManager.FindByEmailAsync(identity.Email), false);
    }

    private async Task<Result> EnsureGoogleLoginLinkedAsync(User user, string subject)
    {
        var logins = await userManager.GetLoginsAsync(user);
        var alreadyLinked = logins.Any(login =>
            login.LoginProvider == LoginProvider && login.ProviderKey == subject);
        if (alreadyLinked) return Result.Success();

        var addLoginResult = await userManager.AddLoginAsync(
            user,
            new UserLoginInfo(LoginProvider, subject, LoginProvider));

        return addLoginResult.Succeeded ? Result.Success() : Error.Unauthorized();
    }
}
