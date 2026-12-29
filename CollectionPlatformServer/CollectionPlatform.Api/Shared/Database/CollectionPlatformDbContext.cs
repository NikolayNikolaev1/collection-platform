namespace CollectionPlatform.Api.Shared.Database;

using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public sealed class CollectionPlatformDbContext : IdentityUserContext<User, Guid>
{
    public CollectionPlatformDbContext(DbContextOptions<CollectionPlatformDbContext> options)
        : base(options) { }

    public DbSet<Tenant> Tenants { get; set; }

    public DbSet<TenantMembership> TenantMemberships { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(CollectionPlatformDbContext).Assembly);
        builder.Entity<IdentityUserClaim<Guid>>(b => b.ToTable("UserClaims"));
        builder.Entity<IdentityUserLogin<Guid>>(b => b.ToTable("UserLogins"));
        builder.Entity<IdentityUserToken<Guid>>(b => b.ToTable("UserTokens"));
    }
}
