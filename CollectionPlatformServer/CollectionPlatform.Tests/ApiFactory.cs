namespace CollectionPlatform.Tests;

using CollectionPlatform.Api.Features.Authentication.GoogleLogin;
using CollectionPlatform.Api.Shared.Auth.Email;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string TestConnectionString =
        "Server=.;Database=CollectionPlatform_Tests;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    public CapturingEmailSender EmailSender { get; } = new();
    public StubGoogleIdentityValidator GoogleIdentityValidator { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting(
            "ConnectionStrings:DefaultConnection",
            TestConnectionString);
        builder.UseSetting("Jwt:Key", "IntegrationTestSigningKey_MustBe32Chars!");
        builder.UseSetting("Jwt:Issuer", "CollectionPlatform");
        builder.UseSetting("Jwt:Audience", "CollectionPlatform.Api");
        builder.UseSetting("Google:ClientId", "integration-test-google-client-id");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(EmailSender);
            services.RemoveAll<IGoogleIdentityValidator>();
            services.AddSingleton<IGoogleIdentityValidator>(GoogleIdentityValidator);
        });
    }
}
