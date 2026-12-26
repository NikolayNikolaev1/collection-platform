namespace CollectionPlatform.Tests.Features.Authentication.UserLogin;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Shared.Auth.Session;
using CollectionPlatform.Tests;

public sealed class UserLoginTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_ReturnsTokens_WhenCredentialsAreValid()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, email);

        var response = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = AuthenticationTestHelpers.ValidPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tokens = await response.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(tokens);
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordIsInvalid()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, email);

        var response = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = "WrongPassword1!" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenAccountIsLockedOut()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, email);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var failed = await _client.PostAsJsonAsync(
                AuthRoutes.Login,
                new { email, password = "WrongPassword1!" });
            Assert.Equal(HttpStatusCode.Unauthorized, failed.StatusCode);
        }

        var locked = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = AuthenticationTestHelpers.ValidPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
    }
}
