namespace CollectionPlatform.Api.Features.Tenant.TenantMembership.MembershipInvite;

internal static class MembershipInviteMessages
{
    public const string InvalidRole = "Invitations can assign the Admin or Member role only.";
    public const string CannotInviteSelf = "You cannot invite yourself to this tenant.";
    public const string AlreadyMember = "This user is already a member of the tenant.";
    public const string AlreadyInvited = "This user already has a pending invitation.";
}
