namespace FreshCart.Common.Configuration;
public sealed class PasswordRecoveryOptions
{
    public const string SectionName = "PasswordRecovery";
    public string? ResetUrl { get; set; }

    public string Language { get; set; } = ApplicationLanguages.English;
}
