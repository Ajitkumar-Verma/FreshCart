using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Shopping;
public sealed class LoyaltyParticipationRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public bool? Enabled { get; set; }
}
