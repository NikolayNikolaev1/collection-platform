namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRemove;

internal static class MembershipRemoveMessages
{
    public const string CannotRemoveOwner = "The tenant owner cannot leave or be removed.";
    public const string MemberNotActive = "Only active members can be removed.";
}
