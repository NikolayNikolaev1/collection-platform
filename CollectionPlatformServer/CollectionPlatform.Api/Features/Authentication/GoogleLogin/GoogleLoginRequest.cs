namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

using System.ComponentModel.DataAnnotations;

public sealed record GoogleLoginRequest
{
    [Required]
    public string IdToken { get; init; } = string.Empty;
}
