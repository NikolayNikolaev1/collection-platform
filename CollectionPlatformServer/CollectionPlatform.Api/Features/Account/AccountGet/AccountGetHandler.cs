namespace CollectionPlatform.Api.Features.Account.AccountGet;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;
using System.Security.Claims;

public sealed class AccountGetHandler(UserManager<User> userManager) : IScopedService
{
    public async Task<Result<AccountResponse>> HandleAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUser.GetRequiredUserAsync(principal, userManager);
        if (userResult.IsFailure) return userResult.Error!;

        var user = userResult.Value;
        return Result.Success(new AccountResponse(
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            await userManager.HasPasswordAsync(user)));
    }
}
