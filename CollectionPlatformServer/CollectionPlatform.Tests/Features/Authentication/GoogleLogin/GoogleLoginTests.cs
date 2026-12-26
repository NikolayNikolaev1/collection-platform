namespace CollectionPlatform.Tests.Features.Authentication.GoogleLogin;

using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Features.Authentication.GoogleLogin;
using CollectionPlatform.Api.Shared.Auth.Session;
using CollectionPlatform.Api.Shared.Domain.Entities;
using CollectionPlatform.Tests;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public sealed class GoogleLoginTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory = factory;
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GoogleLogin_ReturnsUnauthorized_WhenTokenIsInvalid()
    {
        var response = await _client.PostAsJsonAsync(
            AuthRoutes.GoogleLogin,
            new { idToken = "invalid-google-token" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GoogleLogin_ReturnsUnauthorized_WhenEmailIsUnverified()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var idToken = $"unverified-{Guid.NewGuid():N}";
        _factory.GoogleIdentityValidator.SetIdentity(
            idToken,
            new GoogleIdentity("google-unverified-subject", email, EmailVerified: false));

        var response = await _client.PostAsJsonAsync(AuthRoutes.GoogleLogin, new { idToken });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GoogleLogin_CreatesUserAndLogin_WhenGoogleAccountIsNew()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var subject = $"google-{Guid.NewGuid():N}";
        var idToken = $"new-user-{Guid.NewGuid():N}";
        _factory.GoogleIdentityValidator.SetIdentity(idToken, new GoogleIdentity(subject, email, EmailVerified: true));

        var response = await _client.PostAsJsonAsync(AuthRoutes.GoogleLogin, new { idToken });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tokens = await response.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(tokens);
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await userManager.FindByLoginAsync(GoogleLoginHandler.LoginProvider, subject);
        Assert.NotNull(user);
        Assert.Equal(email, user.Email);
        Assert.True(user.EmailConfirmed);
        Assert.False(await userManager.HasPasswordAsync(user));
        Assert.Equal(ReadUserId(tokens.AccessToken), user.Id);
        Assert.Equal(1, _factory.EmailSender.WelcomeCount(email));
    }

    [Fact]
    public async Task GoogleLogin_LinksExistingPasswordUser_WhenEmailMatches()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        await AuthenticationTestHelpers.RegisterAsync(_client, email);

        var subject = $"google-{Guid.NewGuid():N}";
        var idToken = $"link-existing-{Guid.NewGuid():N}";
        _factory.GoogleIdentityValidator.SetIdentity(idToken, new GoogleIdentity(subject, email, EmailVerified: true));

        var response = await _client.PostAsJsonAsync(AuthRoutes.GoogleLogin, new { idToken });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tokens = await response.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(tokens);

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var passwordUser = await userManager.FindByEmailAsync(email);
        var googleUser = await userManager.FindByLoginAsync(GoogleLoginHandler.LoginProvider, subject);
        Assert.NotNull(passwordUser);
        Assert.NotNull(googleUser);
        Assert.Equal(passwordUser.Id, googleUser.Id);
        Assert.Equal(passwordUser.Id, ReadUserId(tokens.AccessToken));
        Assert.True(await userManager.HasPasswordAsync(passwordUser));
        Assert.Equal(1, _factory.EmailSender.WelcomeCount(email));
    }

    [Fact]
    public async Task GoogleLogin_ReturnsTokens_WhenGoogleLoginIsAlreadyLinked()
    {
        var email = AuthenticationTestHelpers.UniqueEmail();
        var subject = $"google-{Guid.NewGuid():N}";
        var idToken = $"already-linked-{Guid.NewGuid():N}";
        _factory.GoogleIdentityValidator.SetIdentity(idToken, new GoogleIdentity(subject, email, EmailVerified: true));

        var firstResponse = await _client.PostAsJsonAsync(AuthRoutes.GoogleLogin, new { idToken });
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        var firstTokens = await firstResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(firstTokens);

        var secondResponse = await _client.PostAsJsonAsync(AuthRoutes.GoogleLogin, new { idToken });
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        var secondTokens = await secondResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(secondTokens);
        Assert.Equal(ReadUserId(firstTokens.AccessToken), ReadUserId(secondTokens.AccessToken));

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var usersWithEmail = userManager.Users.Where(user => user.Email == email).ToList();
        Assert.Single(usersWithEmail);
        Assert.Equal(1, _factory.EmailSender.WelcomeCount(email));
    }

    private static Guid ReadUserId(string accessToken)
    {
        var payload = accessToken.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + ((4 - (payload.Length % 4)) % 4), '=');
        using var document = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
        return Guid.Parse(document.RootElement.GetProperty("sub").GetString()!);
    }
}
