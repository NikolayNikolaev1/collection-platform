namespace CollectionPlatform.Api.Features.Tenant.TenantCreate;

using Microsoft.EntityFrameworkCore;
using Shared.Auth;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Domain.Enums;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class TenantCreateHandler(CollectionPlatformDbContext dbContext) : IScopedService
{
    public async Task<Result<TenantResponse>> HandleAsync(
        ClaimsPrincipal principal,
        TenantCreateRequest request,
        CancellationToken cancellationToken)
    {
        var userIdResult = CurrentUser.GetId(principal);
        if (userIdResult.IsFailure) return userIdResult.Error!;

        var nameResult = await TenantNameRules.NormalizeAndEnsureUnique(
            dbContext,
            request.Name,
            tenantId: null,
            cancellationToken);
        if (nameResult.IsFailure) return nameResult.Error!;

        var tenant = new Tenant
        {
            Name = nameResult.Value,
            OwnerId = userIdResult.Value
        };

        dbContext.Tenants.Add(tenant);
        dbContext.TenantMemberships.Add(new TenantMembership
        {
            UserId = userIdResult.Value,
            TenantId = tenant.Id,
            Status = TenantMembershipStatus.Active,
            Role = TenantRole.Owner
        });

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Error.Conflict(TenantMessages.NameAlreadyInUse);
        }

        return Result.Success(new TenantResponse(tenant.Id, tenant.Name, tenant.OwnerId, TenantRole.Owner));
    }
}
