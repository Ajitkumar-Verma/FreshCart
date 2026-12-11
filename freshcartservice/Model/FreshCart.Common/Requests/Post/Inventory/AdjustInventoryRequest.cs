using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Inventory;

/// <summary>Dedicated input contract for InventoryAdjustmentRequest.</summary>
public sealed class AdjustInventoryRequest
{
    [Range(typeof(decimal), ValidationLimits.InventoryInventoryAdjustmentQuantityMinimum, ValidationLimits.InventoryInventoryAdjustmentQuantityMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.InventoryInventoryAdjustmentReasonMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Reason { get; set; } = string.Empty;

    [MaxLength(ValidationLimits.InventoryInventoryAdjustmentNotesMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Notes { get; set; }
}
