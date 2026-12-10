namespace FreshCart.Common.Entities.Shopping;
public sealed class LoyaltyLedgerEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid OrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public byte Kind { get; set; }

    public int Points { get; set; }

    public string NoteCode { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}
