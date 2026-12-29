namespace CollectionPlatform.Api.Features.Account.EmailChangeConfirm;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Auth.Session;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;
using System.Security.Claims;

public sealed class EmailChangeConfirmHandler(
    UserManager<User> userManager,
    AuthSessionService authSessionService) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> HandleAsync(
        ClaimsPrincipal principal,
        EmailChangeConfirmRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUser.GetRequiredUserAsync(principal, userManager);
        if (userResult.IsFailure) return userResult.Error!;

        var user = userResult.Value;
        var newEmail = request.Email.Trim();
        var existingUser = await userManager.FindByEmailAsync(newEmail);
        if (existingUser is not null && existingUser.Id != user.Id)
            return Error.Conflict(EmailChangeConfirmMessages.EmailAlreadyInUse);

        var changeResult = await userManager.ChangeEmailAsync(user, newEmail, request.Token);
        if (!changeResult.Succeeded)
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(request.Token)] = [EmailChangeConfirmMessages.InvalidToken]
            });
        }

        var userNameResult = await userManager.SetUserNameAsync(user, newEmail);
        if (!userNameResult.Succeeded) return Error.Failure("The user name could not be updated.");

        return await authSessionService.ReissueAsync(user, cancellationToken);
    }
}
