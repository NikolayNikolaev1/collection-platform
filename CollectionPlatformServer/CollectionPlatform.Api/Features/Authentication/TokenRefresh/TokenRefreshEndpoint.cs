namespace CollectionPlatform.Api.Features.Authentication.TokenRefresh;

using CollectionPlatform.Api.Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;

internal sealed class TokenRefreshEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AuthRoutes.Refresh, HandleAsync)
            .WithName("TokenRefresh")
            .WithTags("Authentication")
            .Accepts<TokenRefreshRequest>("application/json")
            .Produces<AuthTokensResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        TokenRefreshRequest request,
        TokenRefreshHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(request, handler.HandleAsync, cancellationToken);
}
