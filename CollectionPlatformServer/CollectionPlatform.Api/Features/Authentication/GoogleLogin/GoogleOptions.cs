namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

public sealed class GoogleOptions
{
    public const string SectionName = "Google";

    public string ClientId { get; set; } = string.Empty;
}
