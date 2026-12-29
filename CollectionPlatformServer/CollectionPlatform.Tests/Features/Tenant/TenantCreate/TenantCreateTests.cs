namespace CollectionPlatform.Tests.Features.Tenant.TenantCreate;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Tenant;
using CollectionPlatform.Tests;

public sealed class TenantCreateTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task TenantCreate_CreatesOwnerMembership()
    {
        var tokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());
        var name = AuthenticationTestHelpers.UniqueTenantName();

        using var request = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            TenantRoutes.Create,
            tokens.AccessToken,
            new { name });
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tenant = await response.Content.ReadFromJsonAsync<TenantResponse>(AuthenticationTestHelpers.JsonOptions);
        Assert.NotNull(tenant);
        Assert.Equal(name, tenant.Name);
        Assert.Equal("Owner", tenant.Role.ToString());
    }

    [Fact]
    public async Task TenantCreate_ReturnsConflict_WhenNameAlreadyExists()
    {
        var tokens = await AuthenticationTestHelpers.RegisterAsync(
            _client,
            AuthenticationTestHelpers.UniqueEmail());
        var name = AuthenticationTestHelpers.UniqueTenantName();

        using var firstRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            TenantRoutes.Create,
            tokens.AccessToken,
            new { name });
        var firstResponse = await _client.SendAsync(firstRequest);
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);

        using var secondRequest = AuthenticationTestHelpers.Authorized(
            HttpMethod.Post,
            TenantRoutes.Create,
            tokens.AccessToken,
            new { name });
        var secondResponse = await _client.SendAsync(secondRequest);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }
}
