namespace CollectionPlatform.Api.Features.Tenant.TenantList;

using Microsoft.EntityFrameworkCore;
using Shared.Auth;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Enums;
using Shared.Results;
using System.Security.Claims;

public sealed class TenantListHandler(CollectionPlatformDbContext dbContext) : IScopedService
{
    public async Task<Result<IReadOnlyList<TenantResponse>>> HandleAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var userIdResult = CurrentUser.GetId(principal);
        if (userIdResult.IsFailure) return userIdResult.Error!;

        var tenants = await dbContext.TenantMemberships
            .AsNoTracking()
            .Where(membership =>
                membership.UserId == userIdResult.Value
                && membership.Status == TenantMembershipStatus.Active)
            .OrderBy(membership => membership.Tenant.Name)
            .Select(membership => new TenantResponse(
                membership.Tenant.Id,
                membership.Tenant.Name,
                membership.Tenant.OwnerId,
                membership.Role))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<TenantResponse>>(tenants);
    }
}
