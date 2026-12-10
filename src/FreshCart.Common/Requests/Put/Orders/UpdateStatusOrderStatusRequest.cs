using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Put.Orders;

/// <summary>Dedicated input contract for OrderStatusRequest.</summary>
public sealed class UpdateStatusOrderStatusRequest
{
    [Range(OrderStatuses.Confirmed, OrderStatuses.Cancelled, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }

    [MaxLength(500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Note { get; set; }

    [MaxLength(300, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? CustomerNote { get; set; }
}
