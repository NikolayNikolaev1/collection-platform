namespace CollectionPlatform.Api.Shared.Auth;

using Shared.Discovery;

public sealed class DevelopmentEmailSender(
    ILogger<DevelopmentEmailSender> logger,
    IConfiguration configuration) : IEmailSender, ISingletonService
{
    public Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken)
    {
        var frontendBaseUrl = configuration["App:FrontendBaseUrl"] ?? "http://localhost:4200";
        var resetUrl =
            $"{frontendBaseUrl.TrimEnd('/')}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(resetToken)}";

        logger.LogInformation(
            "Password reset requested for {Email}. Token: {ResetToken}. Reset URL: {ResetUrl}",
            email,
            resetToken,
            resetUrl);

        return Task.CompletedTask;
    }
}
