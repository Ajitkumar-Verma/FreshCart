using System.ComponentModel.DataAnnotations;
namespace FreshCart.Common.Orders;

public sealed class ReturnUpdateRequest
{
    public byte Status { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
