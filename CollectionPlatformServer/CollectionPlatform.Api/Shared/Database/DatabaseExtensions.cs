namespace CollectionPlatform.Api.Shared.Database;

using Microsoft.EntityFrameworkCore;

internal static class DatabaseExtensions
{
    public static WebApplicationBuilder AddDatabase(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not set.");

        builder.Services.AddDbContext<CollectionPlatformDbContext>(options =>
            options.UseSqlServer(connectionString));

        return builder;
    }
}
