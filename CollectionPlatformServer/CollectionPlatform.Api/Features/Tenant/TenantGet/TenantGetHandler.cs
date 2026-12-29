namespace CollectionPlatform.Api.Features.Tenant.TenantGet;

using Shared.Discovery;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class TenantGetHandler(TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result<TenantResponse>> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var (tenant, membership) = (accessResult.Value.Tenant, accessResult.Value.Membership);
        return Result.Success(new TenantResponse(tenant.Id, tenant.Name, tenant.OwnerId, membership.Role));
    }
}
