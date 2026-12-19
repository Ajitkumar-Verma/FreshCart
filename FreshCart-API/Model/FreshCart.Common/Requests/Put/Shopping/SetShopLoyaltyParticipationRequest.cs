using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for LoyaltyParticipationRequest.</summary>
public sealed class SetShopLoyaltyParticipationRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public bool? Enabled { get; set; }
}
