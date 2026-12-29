namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRemove;

using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Enums;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class MembershipRemoveHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result> HandleAsync(
        Guid tenantId,
        Guid userId,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var target = await tenantAccessService.GetMembershipAsync(userId, tenantId, cancellationToken);
        if (target is null) return Error.NotFound(TenantMessages.MembershipNotFound);
        if (target.Status != TenantMembershipStatus.Active) return Error.Conflict(MembershipRemoveMessages.MemberNotActive);
        if (target.Role == TenantRole.Owner) return Error.Forbidden(MembershipRemoveMessages.CannotRemoveOwner);

        var isSelf = userId == accessResult.Value.UserId;

        if (!isSelf)
        {
            var caller = accessResult.Value.Membership;
            var managerResult = TenantAccessService.RequireManager(caller);
            if (managerResult.IsFailure) return managerResult.Error!;

            if (caller.Role == TenantRole.Admin && target.Role != TenantRole.Member) return Error.Forbidden(TenantMessages.Forbidden);
        }

        target.Status = TenantMembershipStatus.Removed;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
