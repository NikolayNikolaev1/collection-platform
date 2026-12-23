namespace CollectionPlatform.Api.Features.Authentication.UserRegister;

using System.ComponentModel.DataAnnotations;

public sealed record UserRegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; init; } = string.Empty;
}
