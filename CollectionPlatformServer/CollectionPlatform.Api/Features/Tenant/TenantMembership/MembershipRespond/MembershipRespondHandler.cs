namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRespond;

using Shared.Auth;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Enums;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class MembershipRespondHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService) : IScopedService
{
    public async Task<Result> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal principal,
        MembershipRespondRequest request,
        CancellationToken cancellationToken)
    {
        var userIdResult = CurrentUser.GetId(principal);
        if (userIdResult.IsFailure) return userIdResult.Error!;

        var tenantResult = await tenantAccessService.GetTenantAsync(tenantId, cancellationToken);
        if (tenantResult.IsFailure) return tenantResult.Error!;

        var membership = await tenantAccessService.GetMembershipAsync(
            userIdResult.Value,
            tenantId,
            cancellationToken);

        if (membership is null) return Error.NotFound(TenantMessages.MembershipNotFound);

        if (membership.Status != TenantMembershipStatus.Invited) return Error.Conflict(MembershipRespondMessages.NotInvited);

        membership.Status = request.Accepted
            ? TenantMembershipStatus.Active
            : TenantMembershipStatus.Declined;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
