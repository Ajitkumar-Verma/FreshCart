namespace FreshCart.Common.Configuration;
public sealed class EmailVerificationOptions
{
    public const string SectionName = "EmailVerification";
    public string VerifyUrl { get; set; } = string.Empty;

    public string Language { get; set; } = ApplicationLanguages.English;
}
