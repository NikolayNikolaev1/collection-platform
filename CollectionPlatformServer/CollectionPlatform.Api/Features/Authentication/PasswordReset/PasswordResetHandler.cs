namespace CollectionPlatform.Api.Features.Authentication.PasswordReset;

using CollectionPlatform.Api.Shared.Auth.Session;
using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;

public sealed class PasswordResetHandler(
    UserManager<User> userManager,
    RefreshTokenService refreshTokenService) : IScopedService
{
    public async Task<Result> HandleAsync(PasswordResetRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(request.Token)] = [PasswordResetMessages.InvalidToken]
            });
        }

        var resetResult = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!resetResult.Succeeded)
        {
            var errors = resetResult.Errors
                .GroupBy(error => error.Code.Contains("Password", StringComparison.OrdinalIgnoreCase)
                    ? nameof(request.NewPassword)
                    : nameof(request.Token))
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray());

            return Error.Validation(errors);
        }

        return await refreshTokenService.RevokeAsync(user);
    }
}
