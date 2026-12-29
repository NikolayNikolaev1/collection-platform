namespace CollectionPlatform.Tests.Features.Account.EmailChangeConfirm;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Account;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Shared.Auth.Session;
using CollectionPlatform.Tests;

public sealed class EmailChangeConfirmTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task EmailChangeConfirm_UpdatesEmail_AndReissuesTokens()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var newEmail = AuthenticationTestHelpers.UniqueEmail();
        var tokens = await AuthenticationTestHelpers.RegisterAsync(_client, email);

        using var changeRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.Email,
            tokens.AccessToken,
            new { email = newEmail, currentPassword = AuthenticationTestHelpers.ValidPassword });
        var changeResponse = await _client.SendAsync(changeRequest);
        Assert.Equal(HttpStatusCode.NoContent, changeResponse.StatusCode);

        var changeToken = _factory.EmailSender.GetEmailChangeToken(newEmail);
        Assert.False(string.IsNullOrWhiteSpace(changeToken));

        using var confirmRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.EmailConfirm,
            tokens.AccessToken,
            new { email = newEmail, token = changeToken });
        var confirmResponse = await _client.SendAsync(confirmRequest);

        Assert.Equal(HttpStatusCode.OK, confirmResponse.StatusCode);
        var newTokens = await confirmResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(newTokens);

        var oldLogin = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email, password = AuthenticationTestHelpers.ValidPassword });
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);

        var newLogin = await _client.PostAsJsonAsync(
            AuthRoutes.Login,
            new { email = newEmail, password = AuthenticationTestHelpers.ValidPassword });
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [Fact]
    public async Task EmailChangeConfirm_ReturnsBadRequest_WhenTokenIsInvalid()
    {
        var tokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.EmailConfirm,
            tokens.AccessToken,
            new { email = AuthenticationTestHelpers.UniqueEmail(), token = "invalid-token" });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
