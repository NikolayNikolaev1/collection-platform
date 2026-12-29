namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRemove;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class MembershipRemoveEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete(TenantRoutes.Membership, HandleAsync)
            .WithName("MembershipRemove")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        Guid userId,
        ClaimsPrincipal user,
        MembershipRemoveHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            ct => handler.HandleAsync(tenantId, userId, user, ct),
            cancellationToken);
}
