namespace CollectionPlatform.Api.Features.Authentication.TokenRefresh;

using CollectionPlatform.Api.Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;

public sealed class TokenRefreshHandler(
    RefreshTokenService refreshTokenService,
    AuthSessionService authSessionService) : IScopedService
{
    public async Task<Result<AuthTokensResponse>> HandleAsync(
        TokenRefreshRequest request,
        CancellationToken cancellationToken)
    {
        var userResult = await refreshTokenService.FindUserAsync(request.RefreshToken, cancellationToken);
        if (userResult.IsFailure) return userResult.Error!;

        return await authSessionService.IssueAsync(userResult.Value, cancellationToken);
    }
}
