namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipInvite;

using Shared.Domain.Enums;
using System.ComponentModel.DataAnnotations;

public sealed record MembershipInviteRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public TenantRole Role { get; init; }
}
