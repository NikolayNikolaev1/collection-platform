namespace CollectionPlatform.Api.Shared.Auth.Email;

public sealed class EmailOptions
{
    public const string SectionName = "EmailConfig";

    public string SMTPServer { get; set; } = string.Empty;

    public int SMTPPort { get; set; }

    public string SenderEmail { get; set; } = string.Empty;

    public string SenderName { get; set; } = string.Empty;
}
