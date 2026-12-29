namespace CollectionPlatform.Api.Features.Tenant.TenantGet;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class TenantGetEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(TenantRoutes.Get, HandleAsync)
            .WithName("TenantGet")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Produces<TenantResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal user,
        TenantGetHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            ct => handler.HandleAsync(tenantId, user, ct),
            cancellationToken);
}
