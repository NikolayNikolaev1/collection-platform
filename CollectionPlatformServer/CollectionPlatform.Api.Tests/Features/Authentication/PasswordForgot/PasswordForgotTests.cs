namespace CollectionPlatform.Api.Tests.Features.Authentication.PasswordForgot;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Features.Authentication.PasswordForgot;
using CollectionPlatform.Api.Tests;

public sealed class PasswordForgotTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task ForgotPassword_ReturnsSameMessage_WhetherOrNotEmailExists()
    {
        var existingEmail = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, existingEmail);

        var existingResponse = await _client.PostAsJsonAsync(
            AuthRoutes.PasswordForgot,
            new { email = existingEmail });
        var missingResponse = await _client.PostAsJsonAsync(
            AuthRoutes.PasswordForgot,
            new { email = AuthenticationTestHelpers.UniqueEmail() });

        Assert.Equal(HttpStatusCode.OK, existingResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, missingResponse.StatusCode);

        var existingBody = await existingResponse.Content.ReadFromJsonAsync<PasswordForgotResult>();
        var missingBody = await missingResponse.Content.ReadFromJsonAsync<PasswordForgotResult>();
        Assert.Equal(existingBody?.Message, missingBody?.Message);
        Assert.Equal(PasswordForgotHandler.GenericMessage, existingBody?.Message);
    }
}
