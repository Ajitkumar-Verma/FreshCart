using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Inventory;
public sealed class ReorderLevelInput
{
    [Range(typeof(decimal), ValidationLimits.InventoryReorderLevelReorderLevelMinimum, ValidationLimits.InventoryReorderLevelReorderLevelMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal ReorderLevel { get; set; }
}
