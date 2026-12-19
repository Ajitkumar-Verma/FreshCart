namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for CartItem.</summary>
public sealed class CartItemResponse
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }

    public Guid? ProductId { get; set; }

    public string? ImageUrl { get; set; }

    public string? Origin { get; set; }

    public string? Season { get; set; }

    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    public string? StorageInstructions { get; set; }

    public string? CertificationName { get; set; }

    public string? CertificationReference { get; set; }

    public Guid ShopId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal UnitQuantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal LineTotal { get; set; }

    public bool IsAvailable { get; set; }

    public bool IsDeleted { get; set; }
}
