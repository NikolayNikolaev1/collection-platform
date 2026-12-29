namespace CollectionPlatform.Api.Shared.Database.Configurations;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants");
        builder.HasKey(tenant => tenant.Id);
        builder.Property(tenant => tenant.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(tenant => tenant.Name).IsUnique();
        builder.HasOne(tenant => tenant.Owner)
            .WithMany()
            .HasForeignKey(tenant => tenant.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
