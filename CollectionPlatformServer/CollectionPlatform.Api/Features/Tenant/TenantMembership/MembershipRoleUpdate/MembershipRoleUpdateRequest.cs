namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRoleUpdate;

using Shared.Domain.Enums;
using System.ComponentModel.DataAnnotations;

public sealed record MembershipRoleUpdateRequest
{
    [Required]
    public TenantRole Role { get; init; }
}
