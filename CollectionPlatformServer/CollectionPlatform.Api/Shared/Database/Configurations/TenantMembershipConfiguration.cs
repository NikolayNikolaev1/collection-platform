namespace CollectionPlatform.Api.Shared.Database.Configurations;

using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class TenantMembershipConfiguration : IEntityTypeConfiguration<TenantMembership>
{
    public void Configure(EntityTypeBuilder<TenantMembership> builder)
    {
        builder.ToTable("TenantMemberships", table =>
        {
            table.HasCheckConstraint("CK_TenantMemberships_Status", "[Status] <> 0");
            table.HasCheckConstraint("CK_TenantMemberships_Role", "[Role] <> 0");
        });
        builder.HasKey(membership => new { membership.UserId, membership.TenantId });
        builder.Property(membership => membership.Status).HasConversion<int>();
        builder.Property(membership => membership.Role).HasConversion<int>();
        builder.HasOne(membership => membership.User)
            .WithMany(user => user.Memberships)
            .HasForeignKey(membership => membership.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(membership => membership.Tenant)
            .WithMany(tenant => tenant.Members)
            .HasForeignKey(membership => membership.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(membership => membership.TenantId)
            .IsUnique()
            .HasFilter($"[Role] = {(int)TenantRole.Owner}");
    }
}
