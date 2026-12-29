namespace CollectionPlatform.Api.Features.Account.EmailChangeRequest;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class EmailChangeRequestEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(AccountRoutes.Email, HandleAsync)
            .WithName("EmailChangeRequest")
            .WithTags("Account")
            .RequireAuthorization()
            .Accepts<EmailChangeRequestRequest>("application/json")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static Task<IResult> HandleAsync(
        EmailChangeRequestRequest request,
        ClaimsPrincipal user,
        EmailChangeRequestHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.NoContentOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(user, validatedRequest, ct),
            cancellationToken);
}
