namespace CollectionPlatform.Api.Features.Account.TenantInvitationList;

using Microsoft.EntityFrameworkCore;
using Shared.Auth;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Enums;
using Shared.Results;
using System.Security.Claims;

public sealed class TenantInvitationListHandler(CollectionPlatformDbContext dbContext) : IScopedService
{
    public async Task<Result<IReadOnlyList<TenantInvitationListResponse>>> HandleAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken)
    {
        var userIdResult = CurrentUser.GetId(principal);
        if (userIdResult.IsFailure) return userIdResult.Error!;

        var invitations = await dbContext.TenantMemberships
            .AsNoTracking()
            .Where(membership =>
                membership.UserId == userIdResult.Value
                && membership.Status == TenantMembershipStatus.Invited)
            .OrderBy(membership => membership.Tenant.Name)
            .Select(membership => new TenantInvitationListResponse(
                membership.TenantId,
                membership.Tenant.Name,
                membership.Role))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<TenantInvitationListResponse>>(invitations);
    }
}
