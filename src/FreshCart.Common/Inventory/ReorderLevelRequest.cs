using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Inventory;
public sealed class ReorderLevelRequest
{
    [Range(typeof(decimal), "0", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal ReorderLevel { get; set; }
}
