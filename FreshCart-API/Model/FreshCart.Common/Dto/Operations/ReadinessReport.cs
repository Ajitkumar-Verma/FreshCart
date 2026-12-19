using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Operations;

/// <summary>Dedicated dto contract for ReadinessReport.</summary>
public sealed class ReadinessReport
{
    public bool Ready { get; set; }

    public string RuntimeVersion { get; set; } = string.Empty;

    public IReadOnlyList<DTOs.Operations.ReadinessCheck> Checks { get; set; } = Array.Empty<DTOs.Operations.ReadinessCheck>();
}
