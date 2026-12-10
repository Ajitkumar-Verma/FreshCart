using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;
public sealed class ReturnUpdateRequest
{
    public byte Status { get; set; }

    [MaxLength(500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Note { get; set; }
}
