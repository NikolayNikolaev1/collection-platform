namespace CollectionPlatform.Api.Shared.Domain.Entities;

using Enums;

public sealed class TenantMembership
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public Guid TenantId { get; set; }

    public Tenant Tenant { get; set; } = null!;

    public TenantMembershipStatus Status { get; set; }

    public TenantRole Role { get; set; }
}
