using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Shopping;
public sealed class LoyaltyParticipationInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public bool? Enabled { get; set; }
}
