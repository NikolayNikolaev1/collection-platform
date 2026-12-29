namespace CollectionPlatform.Api.Shared.Domain.Entities;

public sealed class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public Guid OwnerId { get; set; }

    public User Owner { get; set; } = null!;

    public ICollection<TenantMembership> Members { get; set; } = [];
}
