namespace CollectionPlatform.Api.Features.Account.EmailChangeConfirm;

using System.ComponentModel.DataAnnotations;

public sealed record EmailChangeConfirmRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Token { get; init; } = string.Empty;
}
