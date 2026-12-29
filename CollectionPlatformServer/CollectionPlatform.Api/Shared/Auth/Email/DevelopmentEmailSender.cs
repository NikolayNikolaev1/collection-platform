namespace CollectionPlatform.Api.Shared.Auth.Email;

using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Shared.Discovery;

public sealed class DevelopmentEmailSender(
    ILogger<DevelopmentEmailSender> logger,
    IConfiguration configuration,
    IOptions<EmailOptions> emailOptions) : IEmailSender, ISingletonService
{
    public async Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken)
    {
        var frontendBaseUrl = configuration["App:FrontendBaseUrl"] ?? "http://localhost:4200";
        var resetUrl = string.Format(
            EmailTemplates.PasswordResetUrl,
            frontendBaseUrl.TrimEnd('/'),
            Uri.EscapeDataString(email),
            Uri.EscapeDataString(resetToken));
        var body = string.Format(EmailTemplates.PasswordResetBody, Environment.NewLine, resetUrl);

        try
        {
            await SendEmailAsync(email, EmailTemplates.PasswordResetSubject, body, cancellationToken);
            logger.PasswordResetEmailSent(email);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.PasswordResetEmailFailed(exception, email);
        }
    }

    public async Task SendWelcomeAsync(string email, CancellationToken cancellationToken)
    {
        var body = string.Format(EmailTemplates.WelcomeBody, Environment.NewLine);

        try
        {
            await SendEmailAsync(email, EmailTemplates.WelcomeSubject, body, cancellationToken);
            logger.WelcomeEmailSent(email);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.WelcomeEmailFailed(exception, email);
        }
    }

    public async Task SendEmailChangeAsync(string email, string changeToken, CancellationToken cancellationToken)
    {
        var frontendBaseUrl = configuration["App:FrontendBaseUrl"] ?? "http://localhost:4200";
        var confirmUrl = string.Format(
            EmailTemplates.EmailChangeUrl,
            frontendBaseUrl.TrimEnd('/'),
            Uri.EscapeDataString(email),
            Uri.EscapeDataString(changeToken));
        var body = string.Format(EmailTemplates.EmailChangeBody, Environment.NewLine, confirmUrl);

        try
        {
            await SendEmailAsync(email, EmailTemplates.EmailChangeSubject, body, cancellationToken);
            logger.EmailChangeEmailSent(email);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.EmailChangeEmailFailed(exception, email);
        }
    }

    public async Task SendTenantInviteAsync(string email, string tenantName, CancellationToken cancellationToken)
    {
        var body = string.Format(EmailTemplates.TenantInviteBody, Environment.NewLine, tenantName);

        try
        {
            await SendEmailAsync(email, EmailTemplates.TenantInviteSubject, body, cancellationToken);
            logger.TenantInviteEmailSent(email);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.TenantInviteEmailFailed(exception, email);
        }
    }

    private async Task SendEmailAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        var options = emailOptions.Value;
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(options.SenderName, options.SenderEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient { Timeout = 10000 };
        await client.ConnectAsync(options.SMTPServer, options.SMTPPort, SecureSocketOptions.None, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
