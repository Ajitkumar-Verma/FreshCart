namespace FreshCart.Common.Constants;
/// <summary>The notification types the customer notification page can filter by: order updates (no product) and product alerts.</summary>
public static class NotificationKinds
{
    public const string Order = "order";
    public const string Product = "product";

    public static readonly IReadOnlyList<string> All = [Order, Product];
}
