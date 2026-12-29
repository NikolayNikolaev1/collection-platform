namespace CollectionPlatform.Api.Features.Account.EmailChangeConfirm;

using Shared.Auth.Session;
using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class EmailChangeConfirmEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AccountRoutes.EmailConfirm, HandleAsync)
            .WithName("EmailChangeConfirm")
            .WithTags("Account")
            .RequireAuthorization()
            .Accepts<EmailChangeConfirmRequest>("application/json")
            .Produces<AuthTokensResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        EmailChangeConfirmRequest request,
        ClaimsPrincipal user,
        EmailChangeConfirmHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(user, validatedRequest, ct),
            cancellationToken);
}
