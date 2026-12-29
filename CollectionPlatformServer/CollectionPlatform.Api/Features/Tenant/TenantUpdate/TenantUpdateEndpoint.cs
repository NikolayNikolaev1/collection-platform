namespace CollectionPlatform.Api.Features.Tenant.TenantUpdate;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class TenantUpdateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(TenantRoutes.Update, HandleAsync)
            .WithName("TenantUpdate")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Accepts<TenantUpdateRequest>("application/json")
            .Produces<TenantResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        TenantUpdateRequest request,
        ClaimsPrincipal user,
        TenantUpdateHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(tenantId, user, validatedRequest, ct),
            cancellationToken);
}
