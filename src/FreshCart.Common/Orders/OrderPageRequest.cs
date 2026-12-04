using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Contracts;
namespace FreshCart.Common.Orders;
public sealed class OrderPageRequest : PageRequest
{
    [Range(0, 6)]
    public byte? Status { get; set; }
}
