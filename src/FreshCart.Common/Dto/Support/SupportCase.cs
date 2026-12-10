namespace FreshCart.Common.Dto.Support;

/// <summary>Dedicated dto contract for SupportCase.</summary>
public sealed class SupportCase
{
    public Guid? OrderItemId { get; set; }

    public byte? IssueType { get; set; }

    public decimal? AffectedQuantity { get; set; }

    public string? ProductName { get; set; }

    public string? UnitName { get; set; }

    public byte Resolution { get; set; }

    public string? ResolutionNote { get; set; }

    public DateTime? ResolvedOn { get; set; }

    public bool CanResolve { get; set; }

    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid? ShopOrderId { get; set; }

    public Guid? ShopId { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public Guid CustomerUserId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public string? ShopName { get; set; }

    public string Subject { get; set; } = string.Empty;

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
