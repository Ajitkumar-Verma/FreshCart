namespace FreshCart.Common.Operations;

public sealed class ReadinessReport
{
    public bool Ready { get; set; }

    public string RuntimeVersion { get; set; } = string.Empty;

    public IReadOnlyList<ReadinessCheck> Checks { get; set; } = Array.Empty<ReadinessCheck>();
}
