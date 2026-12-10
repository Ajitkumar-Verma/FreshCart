using System.Text.Json.Serialization;

namespace FreshCart.Common.Shopping;

public sealed class LoyaltyEntry
{
    public Guid Id { get; set; }
    [JsonIgnore] public Guid UserId { get; set; }
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public byte Kind { get; set; }
    public int Points { get; set; }
    [JsonIgnore] public string NoteCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
}
