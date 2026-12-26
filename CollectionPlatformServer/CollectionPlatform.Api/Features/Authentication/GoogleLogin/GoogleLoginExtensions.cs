namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

internal static class GoogleLoginExtensions
{
    public static WebApplicationBuilder AddGoogle(this WebApplicationBuilder builder)
    {
        // AI TODO: Check if my change is correct.
        var googleClientId = builder.Configuration["Google:ClientId"];
        if (string.IsNullOrWhiteSpace(googleClientId)) throw new InvalidOperationException("Google:ClientId is not set.");

        builder.Services.Configure<GoogleOptions>(builder.Configuration.GetSection(GoogleOptions.SectionName));
        builder.Services.PostConfigure<GoogleOptions>(options =>
        {
            if (!string.IsNullOrWhiteSpace(configuredClientId)) options.ClientId = googleClientId;
        });

        return builder;
    }
}
