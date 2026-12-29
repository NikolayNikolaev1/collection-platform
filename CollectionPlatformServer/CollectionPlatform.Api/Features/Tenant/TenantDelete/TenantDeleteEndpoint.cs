namespace CollectionPlatform.Api.Features.Tenant.TenantDelete;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class TenantDeleteEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(TenantRoutes.Delete, HandleAsync)
            .WithName("TenantDelete")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal user,
        TenantDeleteHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            ct => handler.HandleAsync(tenantId, user, ct),
            cancellationToken);
}
