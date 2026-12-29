namespace CollectionPlatform.Api.Features.Account;

public sealed record AccountResponse(
    string Email,
    string? FirstName,
    string? LastName,
    bool HasPassword);
