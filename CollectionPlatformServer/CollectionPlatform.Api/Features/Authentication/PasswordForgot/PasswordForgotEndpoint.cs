namespace CollectionPlatform.Api.Features.Authentication.PasswordForgot;

using Shared.Discovery;
using Shared.Results;

internal sealed class PasswordForgotEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.PasswordForgot, HandleAsync)
            .WithName("PasswordForgot")
            .WithTags("Authentication")
            .Accepts<PasswordForgotRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem();
    }

    private static Task<IResult> HandleAsync(
        PasswordForgotRequest request,
        PasswordForgotHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(request, handler.HandleAsync, cancellationToken);
}
