namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRoleUpdate;

internal static class MembershipRoleUpdateMessages
{
    public const string InvalidRole = "Role must be Admin or Member.";
    public const string CannotChangeOwner = "The tenant owner role cannot be changed.";
    public const string MemberNotActive = "Only active members can have their role changed.";
}
