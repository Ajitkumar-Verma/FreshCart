using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Shopping;

public sealed class LoyaltyParticipationRequest
{
    [Required] public bool? Enabled { get; set; }
}
