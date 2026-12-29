namespace CollectionPlatform.Api.Shared.Auth.Email;

public interface IEmailSender
{
    Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken);

    Task SendWelcomeAsync(string email, CancellationToken cancellationToken);

    Task SendEmailChangeAsync(string email, string changeToken, CancellationToken cancellationToken);

    Task SendTenantInviteAsync(string email, string tenantName, CancellationToken cancellationToken);
}
