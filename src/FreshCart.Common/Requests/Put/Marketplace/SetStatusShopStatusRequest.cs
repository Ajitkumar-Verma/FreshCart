using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Marketplace;

/// <summary>Dedicated input contract for ShopStatusRequest.</summary>
public sealed class SetStatusShopStatusRequest
{
    [Range(ShopStatus.PendingApproval, ShopStatus.Suspended, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }
}
