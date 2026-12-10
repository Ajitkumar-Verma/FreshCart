using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Inventory;

/// <summary>Dedicated input contract for InventoryAdjustmentRequest.</summary>
public sealed class AdjustInventoryAdjustmentRequest
{
    [Range(typeof(decimal), "-999999999", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal Quantity { get; set; }

    [Required, MaxLength(40)]
    public string Reason { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Notes { get; set; }
}
