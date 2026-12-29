namespace CollectionPlatform.Tests.Features.Account.EmailChangeRequest;

using System.Net;
using CollectionPlatform.Api.Features.Account;
using CollectionPlatform.Tests;

public sealed class EmailChangeRequestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task EmailChangeRequest_SendsTokenToNewEmail()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var newEmail = AuthenticationTestHelpers.UniqueEmail();
        var tokens = await AuthenticationTestHelpers.RegisterAsync(_client, email);

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.Email,
            tokens.AccessToken,
            new { email = newEmail, currentPassword = AuthenticationTestHelpers.ValidPassword });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(_factory.EmailSender.GetEmailChangeToken(newEmail)));
    }

    [Fact]
    public async Task EmailChangeRequest_ReturnsConflict_WhenEmailIsTaken()
    {
        var existingEmail = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, existingEmail);
        var tokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            AccountRoutes.Email,
            tokens.AccessToken,
            new { email = existingEmail, currentPassword = AuthenticationTestHelpers.ValidPassword });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
