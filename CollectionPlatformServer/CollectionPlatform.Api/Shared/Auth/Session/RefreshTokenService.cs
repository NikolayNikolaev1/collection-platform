namespace CollectionPlatform.Api.Shared.Auth.Session;

using CollectionPlatform.Api.Shared.Auth.Jwt;
using Database;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shared.Discovery;
using Shared.Results;
using System.Security.Cryptography;
using System.Text;

public sealed class RefreshTokenService(
    UserManager<User> userManager,
    CollectionPlatformDbContext dbContext,
    IOptions<JwtOptions> jwtOptions) : IScopedService
{
    public const string LoginProvider = "CollectionPlatform";
    public const string TokenName = "RefreshToken";

    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

    public async Task<Result<(string Token, DateTimeOffset ExpiresAt)>> IssueAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var expiresAt = DateTimeOffset.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);
        var storedValue = FormatStoredValue(Hash(token), expiresAt);

        var result = await userManager.SetAuthenticationTokenAsync(user, LoginProvider, TokenName, storedValue);
        if (!result.Succeeded) return Error.Failure(RefreshTokenMessages.PersistFailed);

        return Result.Success((token, expiresAt));
    }

    public async Task<Result<User>> FindUserAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return Error.Unauthorized();

        var hash = Hash(refreshToken);
        var storedTokens = await dbContext.Set<IdentityUserToken<Guid>>()
            .Where(token => token.LoginProvider == LoginProvider && token.Name == TokenName)
            .ToListAsync(cancellationToken);

        foreach (var storedToken in storedTokens)
        {
            if (!TryParse(storedToken.Value, out var storedHash, out var expiresAt)) continue;
            if (!FixedTimeEquals(storedHash, hash)) continue;
            if (expiresAt <= DateTimeOffset.UtcNow) return Error.Unauthorized();

            var user = await userManager.FindByIdAsync(storedToken.UserId.ToString());
            return user is null ? Error.Unauthorized() : Result.Success(user);
        }

        return Error.Unauthorized();
    }

    public async Task<Result> RevokeAsync(User user)
    {
        var result = await userManager.RemoveAuthenticationTokenAsync(user, LoginProvider, TokenName);
        return result.Succeeded
            ? Result.Success()
            : Error.Failure(RefreshTokenMessages.RevokeFailed);
    }

    private static string FormatStoredValue(string hash, DateTimeOffset expiresAt) =>
        $"{hash}|{expiresAt:O}";

    private static bool TryParse(string? value, out string hash, out DateTimeOffset expiresAt)
    {
        hash = string.Empty;
        expiresAt = default;

        if (string.IsNullOrWhiteSpace(value)) return false;

        var separatorIndex = value.IndexOf('|');
        if (separatorIndex <= 0 || separatorIndex == value.Length - 1) return false;

        hash = value[..separatorIndex];
        return DateTimeOffset.TryParse(value[(separatorIndex + 1)..], out expiresAt);
    }

    private static string Hash(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);
        return leftBytes.Length == rightBytes.Length
            && CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }
}
