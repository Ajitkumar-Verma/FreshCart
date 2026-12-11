using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Inventory;

/// <summary>Dedicated input contract for ReorderLevelRequest.</summary>
public sealed class SetReorderLevelRequest
{
    [Range(typeof(decimal), ValidationLimits.InventoryReorderLevelReorderLevelMinimum, ValidationLimits.InventoryReorderLevelReorderLevelMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal ReorderLevel { get; set; }
}
