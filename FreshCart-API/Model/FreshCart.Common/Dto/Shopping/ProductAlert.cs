using System.Text.Json.Serialization;

namespace FreshCart.Common.Dto.Shopping;

/// <summary>Dedicated dto contract for ProductAlert.</summary>
public sealed class ProductAlert
{
    public Guid Id { get; set; }

    [JsonIgnore]
    public Guid UserId { get; set; }

    public Guid ProductVariantId { get; set; }

    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal UnitQuantity { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal CurrentPrice { get; set; }

    public bool IsPublic { get; set; }

    public bool IsAvailable { get; set; }

    public bool StockAlert { get; set; }

    public bool PriceAlert { get; set; }

    public decimal? TargetPrice { get; set; }

    public string PriceCurrencyCode { get; set; } = string.Empty;

    public bool PricePaused { get; set; }

    [JsonIgnore]
    public decimal LastPrice { get; set; }

    [JsonIgnore]
    public string LastCurrencyCode { get; set; } = string.Empty;

    [JsonIgnore]
    public bool LastAvailable { get; set; }

    public DateTime? LastNotifiedOn { get; set; }
}
