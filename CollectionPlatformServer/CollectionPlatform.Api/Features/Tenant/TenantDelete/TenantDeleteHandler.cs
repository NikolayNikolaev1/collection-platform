namespace CollectionPlatform.Api.Features.Tenant.TenantDelete;

using Shared.Database;
using Shared.Discovery;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class TenantDeleteHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var ownerResult = TenantAccessService.RequireOwner(accessResult.Value.Membership);
        if (ownerResult.IsFailure) return ownerResult.Error!;

        dbContext.Tenants.Remove(accessResult.Value.Tenant);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
