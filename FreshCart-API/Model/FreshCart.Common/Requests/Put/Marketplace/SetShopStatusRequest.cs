using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Marketplace;

/// <summary>Dedicated input contract for ShopStatusRequest.</summary>
public sealed class SetShopStatusRequest
{
    [Range(ShopStatus.PendingApproval, ShopStatus.Suspended, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }
}
