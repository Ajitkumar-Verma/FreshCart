using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;
public sealed class SubstitutionDecisionRequest
{
    public bool Approve { get; set; }
}
