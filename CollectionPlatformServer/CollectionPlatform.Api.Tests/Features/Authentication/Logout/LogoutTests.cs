namespace CollectionPlatform.Api.Tests.Features.Authentication.Logout;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Tests;

public sealed class LogoutTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Logout_InvalidatesRefreshToken()
    {
        var registered = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());

        using var logoutRequest = new HttpRequestMessage(HttpMethod.Post, AuthRoutes.Logout);
        logoutRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", registered.AccessToken);
        var logoutResponse = await _client.SendAsync(logoutRequest);

        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        var refreshResponse = await _client.PostAsJsonAsync(
            AuthRoutes.Refresh,
            new { refreshToken = registered.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task Logout_ReturnsUnauthorized_WhenAccessTokenIsMissing()
    {
        var response = await _client.PostAsync(AuthRoutes.Logout, content: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
