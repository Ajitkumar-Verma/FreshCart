using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Orders;
public sealed class OrderPageRequest : PageRequest
{
    [Range(0, 6, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte? Status { get; set; }
}
