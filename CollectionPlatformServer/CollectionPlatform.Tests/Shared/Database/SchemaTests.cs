namespace CollectionPlatform.Tests.Shared.Database;

using CollectionPlatform.Api.Shared.Database;
using CollectionPlatform.Tests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public sealed class SchemaTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task MigratedSchema_ContainsExpectedTables()
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CollectionPlatformDbContext>();
        var tables = await dbContext.Database
            .SqlQueryRaw<string>("SELECT name AS [Value] FROM sys.tables")
            .ToListAsync();

        Assert.Contains("Users", tables);
        Assert.Contains("UserClaims", tables);
        Assert.Contains("UserLogins", tables);
        Assert.Contains("UserTokens", tables);
        Assert.Contains("Tenants", tables);
        Assert.Contains("TenantMemberships", tables);
    }
}
