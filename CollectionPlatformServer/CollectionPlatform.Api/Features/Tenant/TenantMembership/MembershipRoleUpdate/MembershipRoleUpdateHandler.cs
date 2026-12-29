namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRoleUpdate;

using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Enums;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class MembershipRoleUpdateHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result> HandleAsync(
        Guid tenantId,
        Guid userId,
        ClaimsPrincipal principal,
        MembershipRoleUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var managerResult = TenantAccessService.RequireManager(accessResult.Value.Membership);
        if (managerResult.IsFailure) return managerResult.Error!;

        if (request.Role is not (TenantRole.Admin or TenantRole.Member))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(request.Role)] = [MembershipRoleUpdateMessages.InvalidRole]
            });
        }

        var target = await tenantAccessService.GetMembershipAsync(userId, tenantId, cancellationToken);
        if (target is null) return Error.NotFound(TenantMessages.MembershipNotFound);
        if (target.Status != TenantMembershipStatus.Active) return Error.Conflict(MembershipRoleUpdateMessages.MemberNotActive);
        if (target.Role == TenantRole.Owner) return Error.Forbidden(MembershipRoleUpdateMessages.CannotChangeOwner);

        var callerRole = accessResult.Value.Membership.Role;
        if (callerRole == TenantRole.Admin && target.Role != TenantRole.Member)
            return Error.Forbidden(TenantMessages.Forbidden);

        target.Role = request.Role;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
