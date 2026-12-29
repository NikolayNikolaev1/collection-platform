namespace CollectionPlatform.Api.Features.Account.AccountUpdate;

using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;
using System.Security.Claims;

public sealed class AccountUpdateHandler(UserManager<User> userManager) : IScopedService
{
    public async Task<Result<AccountResponse>> HandleAsync(
        ClaimsPrincipal principal,
        AccountUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await CurrentUser.GetRequiredUserAsync(principal, userManager);
        if (userResult.IsFailure) return userResult.Error!;

        var user = userResult.Value;
        user.FirstName = NormalizeName(request.FirstName);
        user.LastName = NormalizeName(request.LastName);

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded) return Error.Failure("The account could not be updated.");

        return Result.Success(new AccountResponse(
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            await userManager.HasPasswordAsync(user)));
    }

    private static string? NormalizeName(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
