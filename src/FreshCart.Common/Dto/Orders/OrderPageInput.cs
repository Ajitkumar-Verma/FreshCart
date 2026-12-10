using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Orders;
public sealed class OrderPageInput : PageRequest
{
    [Range(0, 6, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte? Status { get; set; }
}
