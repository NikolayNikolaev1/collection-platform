namespace CollectionPlatform.Tests.Features.Account.AccountGet;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Account;
using CollectionPlatform.Tests;

public sealed class AccountGetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task AccountGet_ReturnsProfile_WhenAuthenticated()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var tokens = await AuthenticationTestHelpers.RegisterAsync(_client, email);

        using var request = AuthenticationTestHelpers.Authorized(HttpMethod.Get, AccountRoutes.Get, tokens.AccessToken);
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var account = await response.Content.ReadFromJsonAsync<AccountResponse>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(account);
        Assert.Equal(email, account.Email);
        Assert.True(account.HasPassword);
        Assert.Null(account.FirstName);
        Assert.Null(account.LastName);
    }

    [Fact]
    public async Task AccountGet_ReturnsUnauthorized_WhenTokenIsMissing()
    {
        var response = await _client.GetAsync(AccountRoutes.Get);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
