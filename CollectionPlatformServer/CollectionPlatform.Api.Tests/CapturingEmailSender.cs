namespace CollectionPlatform.Api.Tests;

using System.Collections.Concurrent;
using CollectionPlatform.Api.Shared.Auth;

public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentDictionary<string, string> _tokens = new(StringComparer.OrdinalIgnoreCase);

    public Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken)
    {
        _tokens[email] = resetToken;
        return Task.CompletedTask;
    }

    public string? GetToken(string email) =>
        _tokens.TryGetValue(email, out var token) ? token : null;
}
