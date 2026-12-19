namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for ReturnOption.</summary>
public sealed class ReturnOption
{
    public Guid OrderItemId { get; set; }

    public Guid ShopId { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public decimal AvailableQuantity { get; set; }

    public DateTime WindowEndsAt { get; set; }

    public string Instructions { get; set; } = string.Empty;

    public string Rules { get; set; } = string.Empty;
}
