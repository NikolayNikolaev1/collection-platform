namespace CollectionPlatform.Api.Features.Account.AccountGet;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class AccountGetEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(AccountRoutes.Get, HandleAsync)
            .WithName("AccountGet")
            .WithTags("Account")
            .RequireAuthorization()
            .Produces<AccountResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        AccountGetHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            ct => handler.HandleAsync(user, ct),
            cancellationToken);
}
