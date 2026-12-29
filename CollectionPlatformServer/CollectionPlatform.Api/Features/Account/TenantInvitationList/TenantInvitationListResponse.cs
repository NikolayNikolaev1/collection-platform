namespace CollectionPlatform.Api.Features.Account.TenantInvitationList;

using Shared.Domain.Enums;

public sealed record TenantInvitationListResponse(
    Guid TenantId,
    string TenantName,
    TenantRole Role);
