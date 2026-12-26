namespace CollectionPlatform.Tests.Features.Authentication.UserRegister;

using System.Net;
using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Shared.Auth.Session;
using CollectionPlatform.Tests;
using Microsoft.AspNetCore.Mvc;

public sealed class UserRegisterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_ReturnsTokens_WhenRequestIsValid()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();

        var response = await _client.PostAsJsonAsync(
            AuthRoutes.Register,
            new { email, password = AuthenticationTestHelpers.ValidPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tokens = await response.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(tokens);
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));
        Assert.Equal(1, _factory.EmailSender.WelcomeCount(email));
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailAlreadyExists()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, email);

        var response = await _client.PostAsJsonAsync(
            AuthRoutes.Register,
            new { email, password = AuthenticationTestHelpers.ValidPassword });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("This email is already in use.", problem?.Detail);
        Assert.Equal(1, _factory.EmailSender.WelcomeCount(email));
    }

    [Fact]
    public async Task Register_ReturnsBadRequest_WhenPasswordIsWeak()
    {
        var response = await _client.PostAsJsonAsync(
            AuthRoutes.Register,
            new { email = AuthenticationTestHelpers.UniqueEmail(), password = "weak" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
