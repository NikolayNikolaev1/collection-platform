namespace CollectionPlatform.Api.Features.Tenant.TenantList;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class TenantListEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(TenantRoutes.List, HandleAsync)
            .WithName("TenantList")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Produces<IReadOnlyList<TenantResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        TenantListHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            ct => handler.HandleAsync(user, ct),
            cancellationToken);
}
