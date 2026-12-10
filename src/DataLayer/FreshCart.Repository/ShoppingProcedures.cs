namespace FreshCart.Repository;
public static class ShoppingProcedures
{
    public const string AddressGetAll = "dbo.Address_GetAll";
    public const string AddressGetById = "dbo.Address_GetById";
    public const string AddressCreate = "dbo.Address_Create";
    public const string AddressUpdate = "dbo.Address_Update";
    public const string AddressSetDefault = "dbo.Address_SetDefault";
    public const string AddressSoftDelete = "dbo.Address_SoftDelete";
    public const string CartGetByUser = "dbo.Cart_GetByUser";
    public const string CartCreate = "dbo.Cart_Create";
    public const string CartItemGetAll = "dbo.CartItem_GetAll";
    public const string CartItemGetByVariant = "dbo.CartItem_GetByVariant";
    public const string CartItemCreate = "dbo.CartItem_Create";
    public const string CartItemUpdate = "dbo.CartItem_Update";
    public const string CartItemSoftDelete = "dbo.CartItem_SoftDelete";
    public const string WishlistGetAll = "dbo.Wishlist_GetAll";
    public const string WishlistSetReminder = "dbo.Wishlist_SetReminder";
    public const string WishlistGetById = "dbo.Wishlist_GetById";
    public const string WishlistGetByName = "dbo.Wishlist_GetByName";
    public const string WishlistCreate = "dbo.Wishlist_Create";
    public const string WishlistUpdate = "dbo.Wishlist_Update";
    public const string WishlistSoftDelete = "dbo.Wishlist_SoftDelete";
    public const string WishlistItemGetAll = "dbo.WishlistItem_GetAll";
    public const string WishlistItemGetId = "dbo.WishlistItem_GetId";
    public const string WishlistItemCreate = "dbo.WishlistItem_Create";
    public const string WishlistItemRestore = "dbo.WishlistItem_Restore";
    public const string WishlistItemSoftDelete = "dbo.WishlistItem_SoftDelete";
    public const string WishlistItemUpdateQuantity = "dbo.WishlistItem_UpdateQuantity";
}
