using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Orders;
public sealed class DecideSubstitutionRequest
{
    public bool Approve { get; set; }
}
