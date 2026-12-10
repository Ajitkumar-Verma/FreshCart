using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Inventory;
public sealed class ReorderLevelInput
{
    [Range(typeof(decimal), "0", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal ReorderLevel { get; set; }
}
