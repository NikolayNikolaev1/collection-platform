namespace CollectionPlatform.Api.Features.Account.AccountUpdate;

using Shared.Auth;
using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class AccountUpdateEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut(AccountRoutes.Update, HandleAsync)
            .WithName("AccountUpdate")
            .WithTags("Account")
            .RequireAuthorization()
            .Accepts<AccountUpdateRequest>("application/json")
            .Produces<AccountResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        AccountUpdateRequest request,
        ClaimsPrincipal user,
        AccountUpdateHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            request,
            (validatedRequest, ct) => handler.HandleAsync(user, validatedRequest, ct),
            cancellationToken);
}
