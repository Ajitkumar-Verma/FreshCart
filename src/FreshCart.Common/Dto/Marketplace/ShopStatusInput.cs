using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Marketplace;
public sealed class ShopStatusInput
{
    [Range(ShopStatus.PendingApproval, ShopStatus.Suspended, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }
}
