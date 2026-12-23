namespace CollectionPlatform.Api.Features.Authentication.PasswordReset;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;

internal sealed class PasswordResetEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.PasswordReset, HandleAsync)
            .WithName("PasswordReset")
            .WithTags("Authentication")
            .Accepts<PasswordResetRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem();
    }

    private static Task<IResult> HandleAsync(
        PasswordResetRequest request,
        PasswordResetHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(request, handler.HandleAsync, cancellationToken);
}
