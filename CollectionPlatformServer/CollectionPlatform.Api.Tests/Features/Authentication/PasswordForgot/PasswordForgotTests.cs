namespace CollectionPlatform.Api.Tests.Features.Authentication.PasswordForgot;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Tests;

public sealed class PasswordForgotTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task ForgotPassword_ReturnsNoContent_WhetherOrNotEmailExists()
    {
        var existingEmail = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, existingEmail);

        var existingResponse = await _client.PostAsJsonAsync(
            AuthRoutes.PasswordForgot,
            new { email = existingEmail });
        var missingResponse = await _client.PostAsJsonAsync(
            AuthRoutes.PasswordForgot,
            new { email = AuthenticationTestHelpers.UniqueEmail() });

        Assert.Equal(HttpStatusCode.NoContent, existingResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, missingResponse.StatusCode);
        Assert.Empty(await existingResponse.Content.ReadAsByteArrayAsync());
        Assert.Empty(await missingResponse.Content.ReadAsByteArrayAsync());
    }
}
