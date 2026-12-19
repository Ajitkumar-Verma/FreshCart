namespace FreshCart.Common.Contracts;
/// <summary>The sort keys, default key and default direction of every paged list, in one place. A key is allowed here, in the list's stored procedure <c>ORDER BY</c> and as the <c>sortKey</c> of the matching column in the web client.</summary>
public static class ListSortKeys
{
    /// <summary>Administrator user list (<c>api/users/page</c>).</summary>
    public static readonly SortSpec Users = new(["name", "email", "phone", "roles", "createdOn"], "createdOn", true);

    /// <summary>Order and fulfillment lists: shop orders, order emails, pending refunds and disputes, shop returns and support cases, the customer's orders and the administrator order search.</summary>
    public static readonly SortSpec ShopOrders = new(["order", "status", "delivery", "branch", "total", "createdOn"], "createdOn", true);

    public static readonly SortSpec OrderEmails = new(["subject", "recipient", "status", "attempts", "createdOn"], "createdOn", true);

    public static readonly SortSpec PendingRefunds = new(["order", "reason", "amount", "createdOn"], "createdOn");

    public static readonly SortSpec PendingDisputes = new(["order", "reason", "status", "createdOn"], "createdOn");

    public static readonly SortSpec ShopReturns = new(["order", "product", "quantity", "refund", "status", "createdOn"], "createdOn", true);

    public static readonly SortSpec ShopSupportCases = new(["subject", "order", "status", "createdOn"], "createdOn", true);

    public static readonly SortSpec MyOrders = new(["number", "status", "payment", "total", "createdOn"], "createdOn", true);

    public static readonly SortSpec OrderSearch = new(["number", "customer", "status", "payment", "total", "createdOn"], "createdOn", true);

    /// <summary>Storefront and managed product lists (<c>api/products/page</c>, <c>api/products/managed/page</c>).</summary>
    public static readonly SortSpec Products = new(["name", "shop", "category", "price", "createdOn"], "name");

    /// <summary>Category management list (<c>api/categories/management/page</c>).</summary>
    public static readonly SortSpec Categories = new(["name", "slug", "order", "status"], "order");

    /// <summary>Shop inventory list (<c>api/shops/{shopId}/inventory/page</c>).</summary>
    public static readonly SortSpec Inventory = new(["product", "branch", "onHand", "reorderLevel", "status"], "product");

    /// <summary>Published reviews of a product (<c>api/products/{productId}/reviews/page</c>).</summary>
    public static readonly SortSpec Reviews = new(["createdOn", "rating"], "createdOn", true);

    /// <summary>Pending review reports (<c>api/reviews/reports/pending/page</c>).</summary>
    public static readonly SortSpec ReviewReports = new(["createdOn", "reason"], "createdOn");

    /// <summary>Shop member candidates (<c>api/shops/{shopId}/memberships/candidates/page</c>).</summary>
    public static readonly SortSpec Candidates = new(["name", "email"], "name");
    /// <summary>Managed shop list (<c>api/shops/mine/page</c>).</summary>
    public static readonly SortSpec Shops = new(["name", "slug", "status"], "name", false);

    /// <summary>Managed branch list (<c>api/shops/{shopId}/branches/page</c>).</summary>
    public static readonly SortSpec ShopBranches = new(["name", "city", "address", "postalCode", "isActive"], "name", false);

    /// <summary>Shop team list (<c>api/shops/{shopId}/memberships/page</c>).</summary>
    public static readonly SortSpec ShopMemberships = new(["name", "email", "role", "access"], "name", false);

    /// <summary>Branch delivery zone list (<c>.../delivery-zones/page</c>).</summary>
    public static readonly SortSpec DeliveryZones = new(["name", "postalCode", "deliveryFee", "minimumOrder", "isActive"], "postalCode", false);

    /// <summary>Branch delivery slot list (<c>.../delivery-slots/page</c>).</summary>
    public static readonly SortSpec DeliverySlots = new(["startsAt", "endsAt", "capacity", "isActive"], "startsAt", false);

    /// <summary>Administrator and managed coupon lists (<c>api/coupons/page</c>, <c>api/coupons/managed/page</c>).</summary>
    public static readonly SortSpec Coupons = new(["code", "discount", "minimumOrder", "endsAt", "isActive", "createdOn"], "createdOn", true);

    /// <summary>Audit log list (<c>api/audit-logs/page</c>).</summary>
    public static readonly SortSpec AuditLogs = new(["record", "actor", "action", "date"], "date", true);

    /// <summary>Low-stock list (<c>api/shops/{shopId}/inventory/low-stock/page</c>).</summary>
    public static readonly SortSpec LowStock = new(["name", "branch", "onHand", "reorderLevel"], "onHand", false);

    /// <summary>The notification list (<c>api/notifications/page</c>).</summary>
    public static readonly SortSpec Notifications = new(["createdOn", "title"], "createdOn", true);

    /// <summary>The delivery address list (<c>api/addresses/page</c>); <c>default</c> puts the default address first, then the newest.</summary>
    public static readonly SortSpec Addresses = new(["default", "label", "recipient", "city", "postalCode"], "default", false);

    /// <summary>The wishlist list (<c>api/wishlists/page</c>).</summary>
    public static readonly SortSpec Wishlists = new(["createdOn", "name", "reminderOn"], "createdOn", false);

    /// <summary>The products saved in a wishlist (<c>api/wishlists/{wishlistId}/items/page</c>).</summary>
    public static readonly SortSpec WishlistItems = new(["addedAt", "name", "price"], "addedAt", true);

    /// <summary>The reward points history (<c>api/loyalty/ledger/page</c>).</summary>
    public static readonly SortSpec LoyaltyLedger = new(["createdOn", "points", "order"], "createdOn", true);

    /// <summary>The approved shop list (<c>api/shops/page</c>).</summary>
    public static readonly SortSpec ApprovedShops = new(["name", "createdOn"], "name", false);
}
