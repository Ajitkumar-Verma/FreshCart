using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FreshCart.Common.Requests.Post.Marketplace;

/// <summary>Dedicated input contract for DeliverySlotRequest.</summary>
public sealed class CreateDeliverySlotRequest
{
    [JsonConverter(typeof(FlexibleTimeSpanJsonConverter))]
    public TimeSpan StartsAt { get; set; }

    [JsonConverter(typeof(FlexibleTimeSpanJsonConverter))]
    public TimeSpan EndsAt { get; set; }

    [Range(ValidationLimits.MarketplaceDeliverySlotCapacityMinimum, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;
}
