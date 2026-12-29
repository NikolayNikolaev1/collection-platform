namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipList;

using Microsoft.EntityFrameworkCore;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Enums;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class MembershipListHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result<IReadOnlyList<MembershipResponse>>> HandleAsync(
        Guid tenantId,
        MembershipListRequest request,
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var status = request.Status ?? TenantMembershipStatus.Active;
        if (status is TenantMembershipStatus.None)
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(request.Status)] = [MembershipListMessages.InvalidStatus]
            });
        }

        if (status != TenantMembershipStatus.Active)
        {
            var managerResult = TenantAccessService.RequireManager(accessResult.Value.Membership);
            if (managerResult.IsFailure) return managerResult.Error!;
        }

        var memberships = await dbContext.TenantMemberships
            .AsNoTracking()
            .Where(membership => membership.TenantId == tenantId && membership.Status == status)
            .OrderBy(membership => membership.User.Email)
            .Select(membership => new MembershipResponse(
                membership.UserId,
                membership.User.Email ?? string.Empty,
                membership.User.FirstName,
                membership.User.LastName,
                membership.Status,
                membership.Role))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<MembershipResponse>>(memberships);
    }
}
