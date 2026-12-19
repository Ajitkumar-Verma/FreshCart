namespace FreshCart.Common.Configuration;
/// <summary>Typed database connection configuration shared across application layers.</summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";
    public const string ConnectionName = nameof(FreshCart);

    public string FreshCart { get; set; } = string.Empty;
}
