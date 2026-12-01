using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FreshCart.Common.Marketplace;

public sealed class DeliverySlotRequest
{
    [JsonConverter(typeof(FlexibleTimeSpanJsonConverter))]
    public TimeSpan StartsAt { get; set; }

    [JsonConverter(typeof(FlexibleTimeSpanJsonConverter))]
    public TimeSpan EndsAt { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    public bool IsActive { get; set; } = true;
}
