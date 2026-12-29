namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRespond;

public sealed record MembershipRespondRequest
{
    public bool Accepted { get; init; }
}
