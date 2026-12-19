using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Shopping;
public sealed class Cart
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public IReadOnlyList<Entities.Shopping.CartItem> Items { get; set; } = Array.Empty<Entities.Shopping.CartItem>();

    public decimal Subtotal { get; set; }
}
