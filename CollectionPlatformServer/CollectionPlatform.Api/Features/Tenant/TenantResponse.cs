namespace CollectionPlatform.Api.Features.Tenant;

using Shared.Domain.Enums;

public sealed record TenantResponse(
    Guid Id,
    string Name,
    Guid OwnerId,
    TenantRole Role);
