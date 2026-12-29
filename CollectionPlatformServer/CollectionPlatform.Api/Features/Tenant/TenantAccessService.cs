namespace CollectionPlatform.Api.Features.Tenant;

using Microsoft.EntityFrameworkCore;
using Shared.Auth;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Domain.Enums;
using Shared.Results;
using System.Security.Claims;
using TenantMembershipEntity = Shared.Domain.Entities.TenantMembership;

public sealed class TenantAccessService(CollectionPlatformDbContext dbContext) : IScopedService
{
    public async Task<Result<Tenant>> GetTenantAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = await dbContext.Tenants.FirstOrDefaultAsync(
            item => item.Id == tenantId,
            cancellationToken);

        return tenant is null ? Error.NotFound(TenantMessages.NotFound) : Result.Success(tenant);
    }

    public async Task<Result<(Guid UserId, Tenant Tenant, TenantMembershipEntity Membership)>> GetActiveAccessAsync(
        ClaimsPrincipal principal,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var userIdResult = CurrentUser.GetId(principal);
        if (userIdResult.IsFailure) return userIdResult.Error!;

        var accessResult = await GetActiveAccessAsync(userIdResult.Value, tenantId, cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        return Result.Success((userIdResult.Value, accessResult.Value.Tenant, accessResult.Value.Membership));
    }

    public async Task<TenantMembershipEntity?> GetMembershipAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken) =>
        await dbContext.TenantMemberships.FirstOrDefaultAsync(
            item => item.TenantId == tenantId && item.UserId == userId,
            cancellationToken);

    public static Result RequireManager(TenantMembershipEntity membership)
    {
        if (membership.Role is TenantRole.Owner or TenantRole.Admin) return Result.Success();

        return Error.Forbidden(TenantMessages.Forbidden);
    }

    public static Result RequireOwner(TenantMembershipEntity membership)
    {
        if (membership.Role is TenantRole.Owner) return Result.Success();

        return Error.Forbidden(TenantMessages.Forbidden);
    }

    private async Task<Result<(Tenant Tenant, TenantMembershipEntity Membership)>> GetActiveAccessAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var tenantResult = await GetTenantAsync(tenantId, cancellationToken);
        if (tenantResult.IsFailure) return tenantResult.Error!;

        var membership = await dbContext.TenantMemberships.FirstOrDefaultAsync(
            item => item.TenantId == tenantId && item.UserId == userId,
            cancellationToken);

        return membership is null || membership.Status != TenantMembershipStatus.Active
            ? Error.NotFound(TenantMessages.NotFound)
            : Result.Success((tenantResult.Value, membership));
    }
}
