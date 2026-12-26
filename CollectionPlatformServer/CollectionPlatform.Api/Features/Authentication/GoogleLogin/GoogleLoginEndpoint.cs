namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

using CollectionPlatform.Api.Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;

internal sealed class GoogleLoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.GoogleLogin, HandleAsync)
            .WithName("GoogleLogin")
            .WithTags("Authentication")
            .Accepts<GoogleLoginRequest>("application/json")
            .Produces<AuthTokensResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        GoogleLoginRequest request,
        GoogleLoginHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(request, handler.HandleAsync, cancellationToken);
}
