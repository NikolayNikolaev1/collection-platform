namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipInvite;

using Microsoft.AspNetCore.Identity;
using Shared.Auth.Email;
using Shared.Database;
using Shared.Discovery;
using Shared.Domain.Entities;
using Shared.Domain.Enums;
using Shared.Results;
using Shared.Tenants;
using System.Security.Claims;

public sealed class MembershipInviteHandler(
    CollectionPlatformDbContext dbContext,
    TenantAccessService tenantAccessService,
    UserManager<User> userManager,
    IEmailSender emailSender) : IScopedService
{
    public async Task<Result> HandleAsync(
        Guid tenantId,
        ClaimsPrincipal principal,
        MembershipInviteRequest request,
        CancellationToken cancellationToken)
    {
        var accessResult = await tenantAccessService.GetActiveAccessAsync(
            principal,
            tenantId,
            cancellationToken);
        if (accessResult.IsFailure) return accessResult.Error!;

        var managerResult = TenantAccessService.RequireManager(accessResult.Value.Membership);
        if (managerResult.IsFailure) return managerResult.Error!;

        if (request.Role is not (TenantRole.Admin or TenantRole.Member))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                [nameof(request.Role)] = [MembershipInviteMessages.InvalidRole]
            });
        }

        // TODO: Implement inviting emails without accounts.
        var invitedUser = await userManager.FindByEmailAsync(request.Email.Trim());
        if (invitedUser is null) return Error.NotFound(TenantMessages.UserNotFound);

        if (invitedUser.Id == accessResult.Value.UserId) return Error.Conflict(MembershipInviteMessages.CannotInviteSelf);

        var membership = await tenantAccessService.GetMembershipAsync(
            invitedUser.Id,
            tenantId,
            cancellationToken);

        switch (membership?.Status)
        {
            case null:
                dbContext.TenantMemberships.Add(new TenantMembership
                {
                    UserId = invitedUser.Id,
                    TenantId = tenantId,
                    Status = TenantMembershipStatus.Invited,
                    Role = request.Role
                });
                break;
            case TenantMembershipStatus.Active:
                return Error.Conflict(MembershipInviteMessages.AlreadyMember);
            case TenantMembershipStatus.Invited:
                return Error.Conflict(MembershipInviteMessages.AlreadyInvited);
            default:
                membership!.Status = TenantMembershipStatus.Invited;
                membership.Role = request.Role;
                break;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await emailSender.SendTenantInviteAsync(
            invitedUser.Email ?? request.Email.Trim(),
            accessResult.Value.Tenant.Name,
            cancellationToken);

        return Result.Success();
    }
}
