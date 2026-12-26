namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

public interface IGoogleIdentityValidator
{
    Task<GoogleIdentity?> ValidateAsync(string idToken, CancellationToken cancellationToken);
}
