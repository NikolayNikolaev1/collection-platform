namespace CollectionPlatform.Api.Features.Account.PasswordChange;

using System.ComponentModel.DataAnnotations;

public sealed record PasswordChangeRequest
{
    public string? CurrentPassword { get; init; }

    [Required]
    [MinLength(8)]
    public string NewPassword { get; init; } = string.Empty;
}
