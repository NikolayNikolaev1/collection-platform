namespace CollectionPlatform.Api.Shared.Auth.Session;

using CollectionPlatform.Api.Shared.Auth.Jwt;
using Domain.Entities;
using Shared.Discovery;
using Shared.Results;

public sealed class AuthSessionService(
    JwtTokenService jwtTokenService,
    RefreshTokenService refreshTokenService) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> IssueAsync(User user, CancellationToken cancellationToken)
    {
        var (accessToken, accessTokenExpiresAt) = jwtTokenService.CreateAccessToken(user);
        var refreshResult = await refreshTokenService.IssueAsync(user, cancellationToken);

        if (refreshResult.IsFailure) return refreshResult.Error!;

        return Result.Success(new AuthTokensResponse(
            accessToken,
            accessTokenExpiresAt,
            refreshResult.Value.Token,
            refreshResult.Value.ExpiresAt));
    }
}
