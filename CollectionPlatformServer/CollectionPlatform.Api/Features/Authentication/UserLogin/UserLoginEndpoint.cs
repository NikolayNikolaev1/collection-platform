namespace CollectionPlatform.Api.Features.Authentication.UserLogin;

using CollectionPlatform.Api.Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;

internal sealed class UserLoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.Login, HandleAsync)
            .WithName("UserLogin")
            .WithTags("Authentication")
            .Accepts<UserLoginRequest>("application/json")
            .Produces<AuthTokensResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        UserLoginRequest request,
        UserLoginHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(request, handler.HandleAsync, cancellationToken);
}
