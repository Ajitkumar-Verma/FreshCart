namespace FreshCart.Common.Entities.Operations;
public sealed class ReadinessCheck
{
    public string Key { get; set; } = string.Empty;

    public bool Ready { get; set; }

    public bool Required { get; set; }
}
