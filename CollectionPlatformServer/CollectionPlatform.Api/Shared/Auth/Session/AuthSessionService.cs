namespace CollectionPlatform.Api.Shared.Auth.Session;

using Auth.Jwt;
using Discovery;
using Domain.Entities;
using Results;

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

    public async Task<Result<AuthTokensResponse>> ReissueAsync(User user, CancellationToken cancellationToken)
    {
        var revokeResult = await refreshTokenService.RevokeAsync(user);
        if (revokeResult.IsFailure) return revokeResult.Error!;

        return await IssueAsync(user, cancellationToken);
    }
}
