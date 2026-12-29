namespace CollectionPlatform.Api.Features.Tenant.TenantMembership;

using Shared.Domain.Enums;

public sealed record MembershipResponse(
    Guid UserId,
    string Email,
    string? FirstName,
    string? LastName,
    TenantMembershipStatus Status,
    TenantRole Role);
