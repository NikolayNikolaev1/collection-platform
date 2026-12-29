namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipList;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class MembershipListEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(TenantRoutes.Memberships, HandleAsync)
            .WithName("MembershipList")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Produces<IReadOnlyList<MembershipResponse>>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        [AsParameters] MembershipListRequest request,
        ClaimsPrincipal user,
        MembershipListHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            ct => handler.HandleAsync(tenantId, request, user, ct),
            cancellationToken);
}
