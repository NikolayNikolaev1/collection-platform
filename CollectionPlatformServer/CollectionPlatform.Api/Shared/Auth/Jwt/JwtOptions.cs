namespace CollectionPlatform.Api.Shared.Auth.Jwt;

public sealed class JwtOptions
{
    private static readonly int DEFAULT_JWT_ACCESS_MINS = 18;
    private static readonly int DEFAULT_JWT_REFRESH_DAYS = 7;

    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = DEFAULT_JWT_ACCESS_MINS;

    public int RefreshTokenDays { get; set; } = DEFAULT_JWT_REFRESH_DAYS;
}
