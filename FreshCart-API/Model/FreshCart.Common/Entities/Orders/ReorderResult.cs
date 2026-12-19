using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Orders;
public sealed class ReorderResult
{
    public Entities.Shopping.Cart Cart { get; set; } = new();

    public IReadOnlyList<string> UnavailableProducts { get; set; } = Array.Empty<string>();
}
