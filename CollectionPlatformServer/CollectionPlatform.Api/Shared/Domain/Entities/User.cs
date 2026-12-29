namespace CollectionPlatform.Api.Shared.Domain.Entities;

using Microsoft.AspNetCore.Identity;

public sealed class User : IdentityUser<Guid>
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public ICollection<TenantMembership> Memberships { get; set; } = [];
}
