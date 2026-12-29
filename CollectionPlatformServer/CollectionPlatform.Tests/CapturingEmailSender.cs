namespace CollectionPlatform.Tests;

using System.Collections.Concurrent;
using CollectionPlatform.Api.Shared.Auth.Email;

public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentDictionary<string, string> _tokens = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> _emailChangeTokens = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, int> _welcomeCounts = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, int> _inviteCounts = new(StringComparer.OrdinalIgnoreCase);

    public Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken)
    {
        _tokens[email] = resetToken;
        return Task.CompletedTask;
    }

    public Task SendWelcomeAsync(string email, CancellationToken cancellationToken)
    {
        _welcomeCounts.AddOrUpdate(email, 1, (_, count) => count + 1);
        return Task.CompletedTask;
    }

    public Task SendEmailChangeAsync(string email, string changeToken, CancellationToken cancellationToken)
    {
        _emailChangeTokens[email] = changeToken;
        return Task.CompletedTask;
    }

    public Task SendTenantInviteAsync(string email, string tenantName, CancellationToken cancellationToken)
    {
        _inviteCounts.AddOrUpdate(email, 1, (_, count) => count + 1);
        return Task.CompletedTask;
    }

    public string? GetToken(string email) =>
        _tokens.TryGetValue(email, out var token) ? token : null;

    public string? GetEmailChangeToken(string email) =>
        _emailChangeTokens.TryGetValue(email, out var token) ? token : null;

    public int WelcomeCount(string email) =>
        _welcomeCounts.TryGetValue(email, out var count) ? count : 0;

    public int InviteCount(string email) =>
        _inviteCounts.TryGetValue(email, out var count) ? count : 0;
}
