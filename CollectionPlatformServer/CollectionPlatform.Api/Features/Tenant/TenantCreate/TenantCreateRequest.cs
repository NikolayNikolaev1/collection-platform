namespace CollectionPlatform.Api.Features.Tenant.TenantCreate;

using System.ComponentModel.DataAnnotations;

public sealed record TenantCreateRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;
}
