using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Inventory;

public sealed class ReorderLevelRequest
{
    [Range(typeof(decimal), "0", "999999999")]
    public decimal ReorderLevel { get; set; }
}
