namespace CollectionPlatform.Api.Shared.Auth.Email;

public interface IEmailSender
{
    Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken);

    Task SendWelcomeAsync(string email, CancellationToken cancellationToken);
}
