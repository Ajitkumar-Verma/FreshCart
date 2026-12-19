namespace FreshCart.Common.Entities.Shopping;
public sealed class LoyaltyOrderState
{
    public Guid UserId { get; set; }

    public bool Eligible { get; set; }

    public bool AllDelivered { get; set; }

    public int RedeemedPoints { get; set; }

    public decimal CashPaid { get; set; }

    public decimal PrimaryPaid { get; set; }

    public decimal CashRefunded { get; set; }

    public decimal CustomerRefunded { get; set; }

    public long EarnedPosted { get; set; }

    public long ReturnedPosted { get; set; }

    public long RedeemedPosted { get; set; }

    public DateTime NextCheckOn { get; set; }
}
