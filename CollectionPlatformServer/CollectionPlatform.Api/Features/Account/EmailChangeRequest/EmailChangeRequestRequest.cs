namespace CollectionPlatform.Api.Features.Account.EmailChangeRequest;

using System.ComponentModel.DataAnnotations;

public sealed record EmailChangeRequestRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    public string? CurrentPassword { get; init; }
}
