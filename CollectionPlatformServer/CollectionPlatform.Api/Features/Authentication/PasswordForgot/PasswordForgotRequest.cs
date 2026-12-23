namespace CollectionPlatform.Api.Features.Authentication.PasswordForgot;

using System.ComponentModel.DataAnnotations;

public sealed record PasswordForgotRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;
}
