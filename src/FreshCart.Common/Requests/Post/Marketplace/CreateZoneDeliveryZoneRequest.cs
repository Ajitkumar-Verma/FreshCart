using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Marketplace;

/// <summary>Dedicated input contract for DeliveryZoneRequest.</summary>
public sealed class CreateZoneDeliveryZoneRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal DeliveryFee { get; set; }

    [Range(typeof(decimal), "0", "999999999", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal MinimumOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
