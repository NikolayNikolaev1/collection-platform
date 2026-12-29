namespace CollectionPlatform.Api.Features.Account.AccountUpdate;

using System.ComponentModel.DataAnnotations;

public sealed record AccountUpdateRequest
{
    [MaxLength(100)]
    public string? FirstName { get; init; }

    [MaxLength(100)]
    public string? LastName { get; init; }
}
