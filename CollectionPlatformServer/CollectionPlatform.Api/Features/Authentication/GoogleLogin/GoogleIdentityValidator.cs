namespace CollectionPlatform.Api.Features.Authentication.GoogleLogin;

using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using Shared.Discovery;

public sealed class GoogleIdentityValidator(IOptions<GoogleOptions> options) : IGoogleIdentityValidator, ISingletonService
{
    public async Task<GoogleIdentity?> ValidateAsync(string idToken, CancellationToken cancellationToken)
    {
        var isValid = !string.IsNullOrWhiteSpace(idToken) && !string.IsNullOrWhiteSpace(options.Value.ClientId);
        if (!isValid) return null;

        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = [options.Value.ClientId]
                });

            cancellationToken.ThrowIfCancellationRequested();

            return new GoogleIdentity(payload.Subject, payload.Email ?? string.Empty, payload.EmailVerified);
        }
        catch (InvalidJwtException)
        {
            return null;
        }
    }
}
