using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class ReturnUpdateInput
{
    public byte Status { get; set; }

    [MaxLength(500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Note { get; set; }
}
