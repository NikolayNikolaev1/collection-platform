namespace CollectionPlatform.Api.Features.Account.PasswordChange;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Auth.Session;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;
using System.Security.Claims;

public sealed class PasswordChangeHandler(
    UserManager<User> userManager,
    AuthSessionService authSessionService) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> HandleAsync(
        ClaimsPrincipal principal,
        PasswordChangeRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUser.GetRequiredUserAsync(principal, userManager);
        if (userResult.IsFailure) return userResult.Error!;

        var user = userResult.Value;
        var hasPassword = await userManager.HasPasswordAsync(user);
        IdentityResult changeResult;

        if (hasPassword)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                return Error.Validation(new Dictionary<string, string[]>
                {
                    [nameof(request.CurrentPassword)] = [PasswordChangeMessages.CurrentPasswordRequired]
                });
            }

            var passwordValid = await userManager.CheckPasswordAsync(user, request.CurrentPassword);
            if (!passwordValid)
            {
                return Error.Validation(new Dictionary<string, string[]>
                {
                    [nameof(request.CurrentPassword)] = [PasswordChangeMessages.CurrentPasswordInvalid]
                });
            }

            changeResult = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        }
        else
        {
            changeResult = await userManager.AddPasswordAsync(user, request.NewPassword);
        }

        if (!changeResult.Succeeded)
        {
            var errors = changeResult.Errors
                .GroupBy(_ => nameof(request.NewPassword))
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray());

            return Error.Validation(errors);
        }

        return await authSessionService.ReissueAsync(user, cancellationToken);
    }
}
