namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipInvite;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class MembershipInviteEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(TenantRoutes.Memberships, HandleAsync)
            .WithName("MembershipInvite")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Accepts<MembershipInviteRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        MembershipInviteRequest request,
        ClaimsPrincipal user,
        MembershipInviteHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(tenantId, user, validatedRequest, ct),
            cancellationToken);
}
