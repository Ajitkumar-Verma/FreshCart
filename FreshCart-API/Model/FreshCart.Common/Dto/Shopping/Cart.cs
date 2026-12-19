using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Shopping;

/// <summary>Dedicated dto contract for Cart.</summary>
public sealed class Cart
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public IReadOnlyList<DTOs.Shopping.CartItem> Items { get; set; } = Array.Empty<DTOs.Shopping.CartItem>();

    public decimal Subtotal { get; set; }
}
