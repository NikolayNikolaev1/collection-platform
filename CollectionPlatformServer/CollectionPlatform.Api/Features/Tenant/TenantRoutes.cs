namespace CollectionPlatform.Api.Features.Tenant;

public static class TenantRoutes
{
    public const string Prefix = "/api/tenants";
    public const string List = Prefix;
    public const string Create = Prefix;
    public const string Get = Prefix + "/{tenantId:guid}";
    public const string Update = Prefix + "/{tenantId:guid}";
    public const string Delete = Prefix + "/{tenantId:guid}";
    public const string Memberships = Prefix + "/{tenantId:guid}/memberships";
    public const string MembershipRespond = Prefix + "/{tenantId:guid}/memberships/respond";
    public const string MembershipRole = Prefix + "/{tenantId:guid}/memberships/{userId:guid}/role";
    public const string Membership = Prefix + "/{tenantId:guid}/memberships/{userId:guid}";
}
