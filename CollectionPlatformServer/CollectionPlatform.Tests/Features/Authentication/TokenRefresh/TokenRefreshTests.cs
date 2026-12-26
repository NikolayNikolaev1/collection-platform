namespace CollectionPlatform.Tests.Features.Authentication.TokenRefresh;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Shared.Auth.Session;
using CollectionPlatform.Tests;

public sealed class TokenRefreshTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Refresh_RotatesToken_AndRejectsPreviousRefreshToken()
    {
        var registered = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());

        var refreshResponse = await _client.PostAsJsonAsync(
            AuthRoutes.Refresh,
            new { refreshToken = registered.RefreshToken });

        Assert.Equal(HttpStatusCode.OK, refreshResponse.StatusCode);
        var rotated = await refreshResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(rotated);
        Assert.NotEqual(registered.RefreshToken, rotated.RefreshToken);

        var reused = await _client.PostAsJsonAsync(
            AuthRoutes.Refresh,
            new { refreshToken = registered.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);
    }
}
