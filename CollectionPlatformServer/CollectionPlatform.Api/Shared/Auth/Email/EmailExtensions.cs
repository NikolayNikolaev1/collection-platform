namespace CollectionPlatform.Api.Shared.Auth.Email;

internal static class EmailExtensions
{
    public static WebApplicationBuilder AddEmail(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
        var emailOptions = builder.Configuration.GetSection(EmailOptions.SectionName).Get<EmailOptions>() ?? new EmailOptions();
        if (string.IsNullOrWhiteSpace(emailOptions.SMTPServer)) throw new InvalidOperationException("EmailConfig:SMTPServer is not set.");
        if (emailOptions.SMTPPort <= 0) throw new InvalidOperationException("EmailConfig:SMTPPort is not set.");
        if (string.IsNullOrWhiteSpace(emailOptions.SenderEmail)) throw new InvalidOperationException("EmailConfig:SenderEmail is not set.");

        return builder;
    }
}
