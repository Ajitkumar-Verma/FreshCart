using FreshCart.Common.Shopping;

namespace FreshCart.Common.Orders;

public sealed class ReorderResult
{
    public Cart Cart { get; set; } = new();

    public IReadOnlyList<string> UnavailableProducts { get; set; } = Array.Empty<string>();
}
