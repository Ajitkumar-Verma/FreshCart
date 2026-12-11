using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for Cart.</summary>
public sealed class CartResponse
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public IReadOnlyList<ResponseDTOs.Get.Shopping.CartItemResponse> Items { get; set; } = Array.Empty<ResponseDTOs.Get.Shopping.CartItemResponse>();

    public decimal Subtotal { get; set; }
}
