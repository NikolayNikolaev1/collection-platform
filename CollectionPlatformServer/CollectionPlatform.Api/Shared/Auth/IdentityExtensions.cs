namespace CollectionPlatform.Api.Shared.Auth;

using Microsoft.AspNetCore.Identity;
using Shared.Database;
using Shared.Domain.Entities;

internal static class IdentityExtensions
{
    public static WebApplicationBuilder AddIdentity(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.Password.RequiredLength = 8;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<CollectionPlatformDbContext>()
            .AddDefaultTokenProviders()
            .AddSignInManager();

        return builder;
    }
}
