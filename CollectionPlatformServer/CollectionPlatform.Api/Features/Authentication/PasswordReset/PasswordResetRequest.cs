namespace CollectionPlatform.Api.Features.Authentication.PasswordReset;

using System.ComponentModel.DataAnnotations;

public sealed record PasswordResetRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Token { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string NewPassword { get; init; } = string.Empty;
}
