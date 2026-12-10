using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for ReturnCreateRequest.</summary>
public sealed class CreateRequestReturnCreateRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public Guid OrderItemId { get; set; }

    [Range(typeof(decimal), "0.001", "9999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal Quantity { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
