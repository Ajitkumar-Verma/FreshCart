using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ReorderResult.</summary>
public sealed class ReorderResultResponse
{
    public Responses.Get.Shopping.CartResponse Cart { get; set; } = new();

    public IReadOnlyList<string> UnavailableProducts { get; set; } = Array.Empty<string>();
}
