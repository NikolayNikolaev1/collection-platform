namespace CollectionPlatform.Api.Features.Tenant;

using Microsoft.EntityFrameworkCore;
using Shared.Database;
using Shared.Results;
using Shared.Tenants;

internal static class TenantNameRules
{
    public static async Task<Result<string>> NormalizeAndEnsureUnique(
        CollectionPlatformDbContext dbContext,
        string name,
        Guid? tenantId,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim();
        if (normalizedName.Length == 0)
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["Name"] = ["Tenant name is required."]
            });
        }

        var nameTaken = await dbContext.Tenants.AnyAsync(
            tenant => tenant.Name == normalizedName && (tenantId == null || tenant.Id != tenantId),
            cancellationToken);

        return nameTaken
            ? Error.Conflict(TenantMessages.NameAlreadyInUse)
            : Result.Success(normalizedName);
    }
}
