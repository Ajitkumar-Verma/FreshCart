namespace FreshCart.Common.Support;

public sealed class SupportCase
{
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
