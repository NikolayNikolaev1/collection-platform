namespace CollectionPlatform.Api.Features.Authentication.TokenRefresh;

using System.ComponentModel.DataAnnotations;

public sealed record TokenRefreshRequest
{
    [Required]
    public string RefreshToken { get; init; } = string.Empty;
}
