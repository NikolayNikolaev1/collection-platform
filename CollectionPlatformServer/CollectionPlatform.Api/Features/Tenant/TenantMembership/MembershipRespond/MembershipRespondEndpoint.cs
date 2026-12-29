namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipRespond;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class MembershipRespondEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(TenantRoutes.MembershipRespond, HandleAsync)
            .WithName("MembershipRespond")
            .WithTags("Tenant")
            .RequireAuthorization()
            .Accepts<MembershipRespondRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        Guid tenantId,
        MembershipRespondRequest request,
        ClaimsPrincipal user,
        MembershipRespondHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            ct => handler.HandleAsync(tenantId, user, request, ct),
            cancellationToken);
}
