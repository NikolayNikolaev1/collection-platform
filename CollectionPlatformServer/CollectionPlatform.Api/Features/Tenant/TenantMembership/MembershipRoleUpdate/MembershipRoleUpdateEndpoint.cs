namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRoleUpdate;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class MembershipRoleUpdateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(TenantRoutes.MembershipRole, HandleAsync)
            .WithName("MembershipRoleUpdate")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Accepts<MembershipRoleUpdateRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        Guid userId,
        MembershipRoleUpdateRequest request,
        ClaimsPrincipal user,
        MembershipRoleUpdateHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(tenantId, userId, user, validatedRequest, ct),
            cancellationToken);
}
