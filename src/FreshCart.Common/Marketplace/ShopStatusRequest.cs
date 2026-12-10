using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Marketplace;
public sealed class ShopStatusRequest
{
    [Range(ShopStatus.PendingApproval, ShopStatus.Suspended, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }
}
