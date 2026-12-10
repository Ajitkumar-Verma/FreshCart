using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;
public sealed class ProposeSubstitutionRequest
{
    [Range(typeof(decimal), "0.001", "9999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal? Quantity { get; set; }

    public Guid OrderItemId { get; set; }

    public Guid ProductVariantId { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}
