namespace CollectionPlatform.Tests.Features.Account.AccountUpdate;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Account;
using CollectionPlatform.Tests;

public sealed class AccountUpdateTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task AccountUpdate_SavesTrimmedNames()
    {
        var tokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Put,
            AccountRoutes.Update,
            tokens.AccessToken,
            new { firstName = "  Ada  ", lastName = "   " });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var account = await response.Content.ReadFromJsonAsync<AccountResponse>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(account);
        Assert.Equal("Ada", account.FirstName);
        Assert.Null(account.LastName);
    }
}
