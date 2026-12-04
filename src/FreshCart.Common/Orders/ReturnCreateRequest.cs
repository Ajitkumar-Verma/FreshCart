using System.ComponentModel.DataAnnotations;
namespace FreshCart.Common.Orders;

public sealed class ReturnCreateRequest
{
    [Required]
    public Guid OrderItemId { get; set; }

    [Range(typeof(decimal), "0.001", "9999999")]
    public decimal Quantity { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
