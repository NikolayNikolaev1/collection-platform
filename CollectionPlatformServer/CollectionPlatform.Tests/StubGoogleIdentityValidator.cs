namespace CollectionPlatform.Tests;

using System.Collections.Concurrent;
using CollectionPlatform.Api.Features.Authentication.GoogleLogin;

public sealed class StubGoogleIdentityValidator : IGoogleIdentityValidator
{
    private readonly ConcurrentDictionary<string, GoogleIdentity> _identities = new(StringComparer.Ordinal);

    public void SetIdentity(string idToken, GoogleIdentity identity) =>
        _identities[idToken] = identity;

    public Task<GoogleIdentity?> ValidateAsync(string idToken, CancellationToken cancellationToken) =>
        Task.FromResult(_identities.TryGetValue(idToken, out var identity) ? identity : null);
}
