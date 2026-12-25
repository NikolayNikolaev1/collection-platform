namespace CollectionPlatform.Api.Tests.Features.Authentication.PasswordReset;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Tests;

public sealed class PasswordResetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task ResetPassword_UpdatesPassword_AndInvalidatesRefreshToken()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var registered = await AuthenticationTestHelpers.RegisterAsync(_client, email);

        var forgotResponse = await _client.PostAsJsonAsync(AuthRoutes.PasswordForgot, new { email });
        Assert.Equal(HttpStatusCode.NoContent, forgotResponse.StatusCode);

        var resetToken = _factory.EmailSender.GetToken(email);
        Assert.False(string.IsNullOrWhiteSpace(resetToken));

        const string newPassword = "NewPassword1!";
        var resetResponse = await _client.PostAsJsonAsync(
            AuthRoutes.PasswordReset,
            new { email, token = resetToken, newPassword });
        Assert.Equal(HttpStatusCode.NoContent, resetResponse.StatusCode);

        var oldLogin = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = AuthenticationTestHelpers.ValidPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);

        var newLogin = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = newPassword });
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);

        var refreshResponse = await _client.PostAsJsonAsync(
            AuthRoutes.Refresh,
            new { refreshToken = registered.RefreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refreshResponse.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_ReturnsBadRequest_WhenTokenIsInvalid()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, email);

        var response = await _client.PostAsJsonAsync(
            AuthRoutes.PasswordReset,
            new { email, token = "invalid-token", newPassword = "NewPassword1!" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
