namespace FreshCart.Common.Dto.Shopping;
public sealed class LoyaltyEntryDto
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public byte Kind { get; set; }

    public int Points { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
