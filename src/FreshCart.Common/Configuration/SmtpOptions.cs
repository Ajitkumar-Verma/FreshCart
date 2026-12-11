namespace FreshCart.Common.Configuration;
public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = ConfigurationDefaults.SmtpStartTlsPort;

    public bool EnableSsl { get; set; } = true;

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FromAddress { get; set; } = string.Empty;

    public string FromName { get; set; } = ConfigurationDefaults.SenderName;
}
