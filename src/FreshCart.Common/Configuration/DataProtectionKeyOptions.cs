namespace FreshCart.Common.Configuration;

public sealed class DataProtectionKeyOptions
{
    public const string SectionName = "DataProtection";
    public string KeyDirectory { get; set; } = string.Empty;
}
