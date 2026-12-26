namespace CollectionPlatform.Api.Features.Authentication.Logout;

using CollectionPlatform.Api.Shared.Auth.Session;
using Microsoft.AspNetCore.Identity;
using Shared.Auth;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Results;
using System.Security.Claims;

public sealed class LogoutHandler(
    UserManager<User> userManager,
    RefreshTokenService refreshTokenService) : IScopedService
{
    public async Task<Result> HandleAsync(ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (string.IsNullOrWhiteSpace(userId)) return Error.Unauthorized();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Error.Unauthorized();

        return await refreshTokenService.RevokeAsync(user);
    }
}
