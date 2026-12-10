using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FreshCart.Common.Requests.Post.Marketplace;

/// <summary>Dedicated input contract for DeliverySlotRequest.</summary>
public sealed class CreateSlotDeliverySlotRequest
{
    [JsonConverter(typeof(FlexibleTimeSpanJsonConverter))]
    public TimeSpan StartsAt { get; set; }

    [JsonConverter(typeof(FlexibleTimeSpanJsonConverter))]
    public TimeSpan EndsAt { get; set; }

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;
}
