namespace CollectionPlatform.Api.Features.Authentication.UserRegister;

using CollectionPlatform.Api.Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;

internal sealed class UserRegisterEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.Register, HandleAsync)
            .WithName("UserRegister")
            .WithTags("Authentication")
            .Accepts<UserRegisterRequest>("application/json")
            .Produces<AuthTokensResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        UserRegisterRequest request,
        UserRegisterHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(request, handler.HandleAsync, cancellationToken);
}
