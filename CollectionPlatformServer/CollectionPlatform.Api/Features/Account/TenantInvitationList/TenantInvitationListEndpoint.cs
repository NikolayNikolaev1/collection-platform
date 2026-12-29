namespace CollectionPlatform.Api.Features.Account.TenantInvitationList;

using Shared.Discovery;
using Shared.Results;
using System.Security.Claims;

internal sealed class TenantInvitationListEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(AccountRoutes.Invitations, HandleAsync)
            .WithName("TenantInvitationList")
            .WithTags("Account")
            .RequireAuthorization()
            .Produces<IReadOnlyList<TenantInvitationListResponse>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        TenantInvitationListHandler handler,
        CancellationToken cancellationToken) =>
        EndpointResults.OkOrError(
            ct => handler.HandleAsync(user, ct),
            cancellationToken);
}
