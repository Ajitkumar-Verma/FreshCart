using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for ReorderResult.</summary>
public sealed class ReorderResult
{
    public DTOs.Shopping.Cart Cart { get; set; } = new();

    public IReadOnlyList<string> UnavailableProducts { get; set; } = Array.Empty<string>();
}
