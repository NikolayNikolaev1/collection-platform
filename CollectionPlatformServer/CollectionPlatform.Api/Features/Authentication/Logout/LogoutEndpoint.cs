namespace CollectionPlatform.Api.Features.Authentication.Logout;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class LogoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.Logout, HandleAsync)
            .WithName("Logout")
            .WithTags("Authentication")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        LogoutHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            ct => handler.HandleAsync(user, ct),
            cancellationToken);
}
