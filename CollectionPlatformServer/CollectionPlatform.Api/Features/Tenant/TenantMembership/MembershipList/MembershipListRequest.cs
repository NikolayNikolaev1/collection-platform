namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipList;

using Shared.Domain.Enums;

public sealed record MembershipListRequest
{
    public TenantMembershipStatus? Status { get; init; }
}
