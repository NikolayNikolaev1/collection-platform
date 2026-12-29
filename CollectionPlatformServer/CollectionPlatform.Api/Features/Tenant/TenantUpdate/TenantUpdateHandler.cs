namespace CollectionPlatform.Api.Features.Tenant.TenantUpdate;

using Microsoft.EntityFrameworkCore;
using Shared.Database;
using Shared.Discovery;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class TenantUpdateHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result<TenantResponse>> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal principal,
        TenantUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var managerResult = TenantAccessService.RequireManager(accessResult.Value.Membership);
        if (managerResult.IsFailure) return managerResult.Error!;

        var nameResult = await TenantNameRules.NormalizeAndEnsureUnique(
            dbContext,
            request.Name,
            tenantId,
            cancellationToken);
        if (nameResult.IsFailure) return nameResult.Error!;

        var tenant = accessResult.Value.Tenant;
        tenant.Name = nameResult.Value;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Error.Conflict(TenantMessages.NameAlreadyInUse);
        }

        return Result.Success(new TenantResponse(
            tenant.Id,
            tenant.Name,
            tenant.OwnerId,
            accessResult.Value.Membership.Role));
    }
}
