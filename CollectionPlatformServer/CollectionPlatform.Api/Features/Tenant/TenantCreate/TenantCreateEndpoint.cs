namespace CollectionPlatform.Api.Features.Tenant.TenantCreate;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class TenantCreateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(TenantRoutes.Create, HandleAsync)
            .WithName("TenantCreate")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Accepts<TenantCreateRequest>("application/json")
            .Produces<TenantResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        TenantCreateRequest request,
        ClaimsPrincipal user,
        TenantCreateHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(user, validatedRequest, ct),
            cancellationToken);
}
