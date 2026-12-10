namespace FreshCart.Common.Constants;

public static class LoyaltyPolicy
{
    public const string Currency = "INR";
    public const int SpendPerPoint = 100;
    public const int RedemptionPercent = 10;
    public const byte EarnAdjustment = 1;
    public const byte Redeemed = 2;
    public const byte RedemptionReturned = 3;
    public const int PollSeconds = 60;
    public const int CheckMinutes = 5;
    public const int BatchSize = 100;
    public const string EarnNote = "loyalty_earn_note";
    public const string RedeemNote = "loyalty_redeem_note";
    public const string ReturnNote = "loyalty_return_note";
}
