using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Inventory;

/// <summary>Dedicated input contract for ReorderLevelRequest.</summary>
public sealed class SetReorderLevelReorderLevelRequest
{
    [Range(typeof(decimal), "0", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal ReorderLevel { get; set; }
}
