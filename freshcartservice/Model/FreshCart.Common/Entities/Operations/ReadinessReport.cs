using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Operations;
public sealed class ReadinessReport
{
    public bool Ready { get; set; }

    public string RuntimeVersion { get; set; } = string.Empty;

    public IReadOnlyList<Entities.Operations.ReadinessCheck> Checks { get; set; } = Array.Empty<Entities.Operations.ReadinessCheck>();
}
