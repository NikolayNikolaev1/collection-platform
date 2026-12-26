namespace CollectionPlatform.Api.Features.Authentication.UserLogin;

using CollectionPlatform.Api.Shared.Auth.Session;
using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class UserLoginHandler(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    AuthSessionService authSessionService) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> HandleAsync(
        UserLoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null) return Error.Unauthorized();

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (!signInResult.Succeeded) return Error.Unauthorized();

        return await authSessionService.IssueAsync(user, cancellationToken);
    }
}
