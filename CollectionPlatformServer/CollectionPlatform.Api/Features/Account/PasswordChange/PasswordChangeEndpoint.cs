namespace CollectionPlatform.Api.Features.Account.PasswordChange;

using Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class PasswordChangeEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AccountRoutes.Password, HandleAsync)
            .WithName("PasswordChange")
            .WithTags("Account")
            .RequireAuthorization()
            .Accepts<PasswordChangeRequest>("application/json")
            .Produces<AuthTokensResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        PasswordChangeRequest request,
        ClaimsPrincipal user,
        PasswordChangeHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(user, validatedRequest, ct),
            cancellationToken);
}
