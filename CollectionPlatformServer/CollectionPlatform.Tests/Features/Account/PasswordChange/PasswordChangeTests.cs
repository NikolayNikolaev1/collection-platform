namespace CollectionPlatform.Tests.Features.Account.PasswordChange;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Account;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Features.Authentication.GoogleLogin;
using CollectionPlatform.Api.Shared.Auth.Session;
using CollectionPlatform.Tests;

public sealed class PasswordChangeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task PasswordChange_UpdatesPassword_AndReissuesTokens()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var tokens = await AuthenticationTestHelpers.RegisterAsync(_client, email);
        const string newPassword = "NewPassword1!";

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.Password,
            tokens.AccessToken,
            new { currentPassword = AuthenticationTestHelpers.ValidPassword, newPassword });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var newTokens = await response.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(newTokens);

        var oldLogin = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = AuthenticationTestHelpers.ValidPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);

        var newLogin = await _client.PostAsJsonAsync(AuthRoutes.Login, new { email, password = newPassword });
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);

        var refreshResponse = await _client.PostAsJsonAsync(
            AuthRoutes.Refresh,
            new { refreshToken = tokens.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task PasswordChange_ReturnsBadRequest_WhenCurrentPasswordIsWrong()
    {
        var tokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.Password,
            tokens.AccessToken,
            new { currentPassword = "WrongPassword1!", newPassword = "NewPassword1!" });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PasswordChange_SetsPassword_ForGoogleOnlyAccount()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var idToken = $"google-{Guid.NewGuid():N}";
        _factory.GoogleIdentityValidator.SetIdentity(
            idToken,
            new GoogleIdentity($"subject-{Guid.NewGuid():N}", email, EmailVerified: true));

        var googleResponse = await _client.PostAsJsonAsync(AuthRoutes.GoogleLogin, new { idToken });
        var tokens = await googleResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(tokens);

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.Password,
            tokens.AccessToken,
            new { newPassword = "NewPassword1!" });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var login = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = "NewPassword1!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }
}
