using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for AddressRequest.</summary>
public sealed class CreateAddressRequest
{
    [Required, MaxLength(60)]
    public string Label { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string RecipientName { get; set; } = string.Empty;

    [Required, Phone, MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string AddressLine { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [RegularExpression(FreshCart.Common.Constants.GstPolicy.StateCodePattern, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.RegularExpression)]
    public string? StateCode { get; set; }

    [MaxLength(500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? DeliveryInstructions { get; set; }

    public bool IsDefault { get; set; }
}
