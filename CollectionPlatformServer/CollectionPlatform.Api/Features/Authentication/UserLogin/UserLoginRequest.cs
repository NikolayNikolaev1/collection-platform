namespace CollectionPlatform.Api.Features.Authentication.UserLogin;

using System.ComponentModel.DataAnnotations;

public sealed record UserLoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
