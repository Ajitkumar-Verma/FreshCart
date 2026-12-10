using Responses = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for Cart.</summary>
public sealed class CartResponse
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public IReadOnlyList<Responses.Get.Shopping.CartItemResponse> Items { get; set; } = Array.Empty<Responses.Get.Shopping.CartItemResponse>();

    public decimal Subtotal { get; set; }
}
