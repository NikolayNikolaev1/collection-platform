namespace CollectionPlatform.Api.Shared.Auth;

using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Shared.Results;
using System.Security.Claims;

internal static class CurrentUser
{
    public static Result<Guid> GetId(ClaimsPrincipal principal)
    {
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        var isValidUserId = Guid.TryParse(userId, out var parsedUserId);

        return isValidUserId
            ? Result.Success(parsedUserId)
            : Error.Unauthorized();
    }

    public static async Task<Result<User>> GetRequiredUserAsync(
        ClaimsPrincipal principal,
        UserManager<User> userManager)
    {
        var userIdResult = GetId(principal);
        if (userIdResult.IsFailure) return userIdResult.Error!;

        var user = await userManager.FindByIdAsync(userIdResult.Value.ToString());
        return user is null ? Error.Unauthorized() : Result.Success(user);
    }
}
