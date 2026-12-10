using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class SubstitutionDecisionInput
{
    public bool Approve { get; set; }
}
