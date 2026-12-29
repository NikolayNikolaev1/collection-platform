namespace CollectionPlatform.Api.Features.Tenant.TenantUpdate;

using System.ComponentModel.DataAnnotations;

public sealed record TenantUpdateRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;
}
