namespace CollectionPlatform.Tests;

using System.Net.Http.Json;
using CollectionPlatform.Api.Features.Authentication;
using CollectionPlatform.Api.Shared.Auth.Session;

internal static class AuthenticationTestHelpers
{
    public const string ValidPassword = "Password1!";

    public static async Task<AuthTokensResponse> RegisterAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync(
            AuthRoutes.Register,
            new { email, password = ValidPassword });
        response.EnsureSuccessStatusCode();
        var tokens = await response.Content.ReadFromJsonAsync<AuthTokensResponse>();
        Assert.NotNull(tokens);
        return tokens;
    }

    public static string UniqueEmail() => $"user-{Guid.NewGuid():N}@example.com";
}
