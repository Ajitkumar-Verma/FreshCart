namespace FreshCart.Common.Dto.Operations;

/// <summary>Dedicated dto contract for ReadinessCheck.</summary>
public sealed class ReadinessCheck
{
    public string Key { get; set; } = string.Empty;

    public bool Ready { get; set; }

    public bool Required { get; set; }
}
