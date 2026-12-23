namespace CollectionPlatform.Api.Shared.Auth;

public interface IEmailSender
{
    Task SendPasswordResetAsync(string email, string resetToken, CancellationToken cancellationToken);
}
