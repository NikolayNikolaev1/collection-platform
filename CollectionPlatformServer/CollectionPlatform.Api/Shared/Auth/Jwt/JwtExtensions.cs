namespace CollectionPlatform.Api.Shared.Auth.Jwt;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

internal static class JwtExtensions
{
    public static WebApplicationBuilder AddJwt(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
        builder.Services.PostConfigure<JwtOptions>(options =>
        {
            var configuredKey = builder.Configuration["Jwt:Key"];
            if (!string.IsNullOrWhiteSpace(configuredKey)) options.Key = configuredKey;

            if (string.IsNullOrWhiteSpace(options.Issuer)) options.Issuer = "CollectionPlatform";
            if (string.IsNullOrWhiteSpace(options.Audience)) options.Audience = "CollectionPlatform.Api";
        });

        var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        jwtOptions.Key = builder.Configuration["Jwt:Key"] ?? jwtOptions.Key;
        if (string.IsNullOrWhiteSpace(jwtOptions.Key)) throw new InvalidOperationException("Jwt:Key is not set.");
        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer)) jwtOptions.Issuer = "CollectionPlatform";
        if (string.IsNullOrWhiteSpace(jwtOptions.Audience)) jwtOptions.Audience = "CollectionPlatform.Api";

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        return builder;
    }
}
