namespace FreshCart.Common.Constants;

/// <summary>Named format patterns shared by request and application contracts.</summary>
public static class ValidationPatterns
{
    // Paged lists
    public const string SortDirectionPattern = "^(?i)(asc|desc)$";
    public const string NotificationKindPattern = "^(?i)(order|product)$";
    public const string LoyaltyEntryTypePattern = "^(?i)(earned|used)$";

    // Catalog validation
    public const string CatalogCategorySlugPattern = "^[a-z0-9]+(?:-[a-z0-9]+)*$";

    // Marketplace validation
    public const string MarketplaceShopSlugPattern = "^[a-z0-9]+(?:-[a-z0-9]+)*$";
}
