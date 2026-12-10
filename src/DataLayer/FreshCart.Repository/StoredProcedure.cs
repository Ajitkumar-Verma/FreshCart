namespace FreshCart.Repository;

/// <summary>Canonical names for SQL Server stored procedures called by repositories.</summary>
public static class StoredProcedure
{
    public static class Loyalty
    {
        public const string Balance = "dbo.Loyalty_Balance";
        public const string Ledger = "dbo.Loyalty_Ledger";
        public const string Append = "dbo.Loyalty_Append";
        public const string Track = "dbo.Loyalty_Track";
        public const string Due = "dbo.Loyalty_GetDue";
        public const string State = "dbo.Loyalty_OrderState";
        public const string NextCheck = "dbo.Loyalty_SetNextCheck";
        public const string ShopGet = "dbo.Loyalty_ShopGet";
        public const string ShopCreate = "dbo.Loyalty_ShopCreate";
        public const string ShopUpdate = "dbo.Loyalty_ShopUpdate";
    }
    public static class ShoppingSuggestions
    {
        public const string Get = "dbo.ShoppingPreference_Get";
        public const string Create = "dbo.ShoppingPreference_Create";
        public const string Update = "dbo.ShoppingPreference_Update";
        public const string Delete = "dbo.ShoppingPreference_Delete";
        public const string Suggest = "dbo.ShoppingSuggestion_Get";
    }
    public static class ProductAlerts
    {
        public const string GetMine = "dbo.ProductAlert_GetMine";
        public const string GetState = "dbo.ProductAlert_GetState";
        public const string GetDue = "dbo.ProductAlert_GetDue";
        public const string Create = "dbo.ProductAlert_Create";
        public const string Update = "dbo.ProductAlert_Update";
        public const string Delete = "dbo.ProductAlert_Delete";
        public const string DeleteAll = "dbo.ProductAlert_DeleteAll";
        public const string Observe = "dbo.ProductAlert_Observe";
        public const string Notify = "dbo.Notification_CreateProductAlert";
    }
    public static class OrderRevisions
    {
        public const string ProposalCreate = "dbo.Substitution_Create";
        public const string ProposalList = "dbo.Substitution_List";
        public const string ProposalDecide = "dbo.Substitution_Decide";
        public const string GetVersion = "dbo.OrderDocument_GetVersion";
        public const string ReceiptCreate = "dbo.OrderBalanceReceipt_Create";
        public const string ReceiptTotal = "dbo.OrderBalanceReceipt_Total";
        public const string Create = "dbo.OrderRevision_Create";
        public const string Totals = "dbo.Order_ReviseTotals";
        public const string Item = "dbo.OrderItem_Revise";
        public const string PendingCash = "dbo.Payment_RevisePendingCash";
    }
    public static class OrderDocuments
    {
        public const string DocumentGet = "dbo.OrderDocument_Get";
        public const string DocumentCreate = "dbo.OrderDocument_Create";
        public const string RecipientGet = "dbo.OrderRecipient_Get";
        public const string TimelineGet = "dbo.OrderTimeline_Get";
    }

    public static class OrderEmails
    {
        public const string Create = "dbo.OrderEmail_Create";
        public const string CreateInbox = "dbo.Notification_Create";
        public const string Claim = "dbo.OrderEmail_Claim";
        public const string Complete = "dbo.OrderEmail_Complete";
        public const string GetRecent = "dbo.OrderEmail_GetRecent";
        public const string RetryFailed = "dbo.OrderEmail_RetryFailed";
    }

    public static class Catalog
    {
        public const string CategoryGetAll = "dbo.Category_GetAll";
        public const string CategoryGetAllForManagement = "dbo.Category_GetAllForManagement";
        public const string CategoryGetById = "dbo.Category_GetById";
        public const string CategoryGetByIdForManagement = "dbo.Category_GetByIdForManagement";
        public const string CategoryGetBySlug = "dbo.Category_GetBySlug";
        public const string CategoryExists = "dbo.Category_Exists";
        public const string CategoryCreate = "dbo.Category_Create";
        public const string CategoryRestore = "dbo.Category_Restore";
        public const string CategorySetActivation = "dbo.Category_SetActivation";
        public const string CategoryUpdate = "dbo.Category_Update";
        public const string CategorySoftDelete = "dbo.Category_SoftDelete";
        public const string ProductGetAvailable = "dbo.Product_GetAvailable";
        public const string ProductGetById = "dbo.Product_GetById";
        public const string ProductGetManagedByShop = "dbo.Product_GetManagedByShop";
        public const string ProductGetForManagement = "dbo.Product_GetForManagement";
        public const string ProductGetShopId = "dbo.Product_GetShopId";
        public const string ProductCreate = "dbo.Product_Create";
        public const string ProductVariantCreate = "dbo.ProductVariant_Create";
        public const string ProductVariantSkuExists = "dbo.ProductVariant_SkuExists";
        public const string ProductPriceHistoryCreate = "dbo.ProductPriceHistory_Create";
        public const string ProductUpdate = "dbo.Product_Update";
        public const string ProductSoftDelete = "dbo.Product_SoftDelete";
        public const string ProductVariantGetAll = "dbo.ProductVariant_GetAll";
        public const string ProductVariantGetForManagement = "dbo.ProductVariant_GetForManagement";
        public const string ProductVariantGetById = "dbo.ProductVariant_GetById";
        public const string ProductVariantGetProductId = "dbo.ProductVariant_GetProductId";
        public const string ProductVariantClearDefault = "dbo.ProductVariant_ClearDefault";
        public const string ProductVariantUpdate = "dbo.ProductVariant_Update";
        public const string ProductVariantSoftDelete = "dbo.ProductVariant_SoftDelete";
        public const string ProductImageGetByProduct = "dbo.ProductImage_GetByProduct";
        public const string ProductImageGetById = "dbo.ProductImage_GetById";
        public const string ProductImageCreate = "dbo.ProductImage_Create";
        public const string ProductImageUpdate = "dbo.ProductImage_Update";
        public const string ProductImageSoftDelete = "dbo.ProductImage_SoftDelete";
    }

    public static class AccountSecurity
    {
        public const string ConfirmEmail = "dbo.Account_ConfirmEmail";
        public const string Sessions = "dbo.Account_Sessions";
        public const string SessionActive = "dbo.Account_SessionActive";
        public const string RevokeSessions = "dbo.Account_RevokeSessions";
    }

    public static class Listing
    {
        public const string Orders = "dbo.Browse_Orders";
        public const string Mine = "dbo.Browse_Mine";
        public const string Products = "dbo.Browse_Products";
        public const string Candidates = "dbo.Browse_Candidates";
    }

    public static class Support
    {
        public const string ResolveQuality = "dbo.Support_ResolveQuality";
        public const string Get = "dbo.Support_Get";
        public const string ByOrder = "dbo.Support_ByOrder";
        public const string ByShop = "dbo.Support_ByShop";
        public const string Create = "dbo.Support_Create";
        public const string Status = "dbo.Support_Status";
        public const string Messages = "dbo.Support_Messages";
        public const string MessageCreate = "dbo.Support_MessageCreate";
        public const string Attachments = "dbo.Support_Attachments";
        public const string AttachmentGet = "dbo.Support_AttachmentGet";
        public const string AttachmentCreate = "dbo.Support_AttachmentCreate";
    }

    public static class Auth
    {
        public const string UserPictureGet = "dbo.Auth_UserPictureGet";
        public const string UserPictureSet = "dbo.Auth_UserPictureSet";
        public const string UserPasswordUpdate = "dbo.Auth_UserPasswordUpdate";
        public const string RefreshTokenRevokeAll = "dbo.Auth_RefreshTokenRevokeAll";
        public const string RefreshTokenGetActive = "dbo.Auth_RefreshTokenGetActive";
        public const string RefreshTokenCreate = "dbo.Auth_RefreshTokenCreate";
        public const string RefreshTokenRevoke = "dbo.Auth_RefreshTokenRevoke";
        public const string UserGetByEmail = "dbo.Auth_UserGetByEmail";
        public const string UserGetById = "dbo.Auth_UserGetById";
        public const string UserGetAccountById = "dbo.Auth_UserGetAccountById";
        public const string UserGetRoles = "dbo.Auth_UserGetRoles";
        public const string RoleGetByNormalizedName = "dbo.Auth_RoleGetByNormalizedName";
        public const string UserHasActiveRole = "dbo.Auth_UserHasActiveRole";
        public const string UserCreate = "dbo.Auth_UserCreate";
        public const string UserRoleCreate = "dbo.Auth_UserRoleCreate";
        public const string UserGetAll = "dbo.Auth_UserGetAll";
        public const string UserGetRoleAssignments = "dbo.Auth_UserGetRoleAssignments";
        public const string UserGetActiveRoleUserCount = "dbo.Auth_UserGetActiveRoleUserCount";
        public const string UserUpdate = "dbo.Auth_UserUpdate";
        public const string UserSoftDelete = "dbo.Auth_UserSoftDelete";
    }

    public static class Inventory
    {
        public const string SetReorderLevel = "dbo.Inventory_SetReorderLevel";
        public const string UpdateQuantity = "dbo.Inventory_UpdateQuantity";
        public const string CreateStockMovement = "dbo.StockMovement_Create";
        public const string GetByShop = "dbo.Inventory_GetByShop";
        public const string GetLowStockByShop = "dbo.Inventory_GetLowStockByShop";
        public const string GetById = "dbo.Inventory_GetById";
        public const string GetByBranchAndVariant = "dbo.Inventory_GetByBranchAndVariant";
        public const string Create = "dbo.Inventory_Create";
    }

    public static class Tax
    {
        public const string ProductGet = "dbo.ProductTax_Get";
        public const string ProductGetByVariant = "dbo.ProductTax_GetByVariant";
        public const string ProductCreate = "dbo.ProductTax_Create";
        public const string ProductUpdate = "dbo.ProductTax_Update";
        public const string BranchGet = "dbo.BranchTax_Get";
        public const string BranchCreate = "dbo.BranchTax_Create";
        public const string BranchUpdate = "dbo.BranchTax_Update";
    }

    public static class PurchaseReliability
    {
        public const string OrderOwner = "dbo.Purchase_OrderOwner";
        public const string AttemptGet = "dbo.Purchase_AttemptGet";
        public const string AttemptCreate = "dbo.Purchase_AttemptCreate";
        public const string AttemptAcquire = "dbo.Purchase_AttemptAcquire";
        public const string AttemptSetState = "dbo.Purchase_AttemptSetState";
        public const string WebhookGet = "dbo.Purchase_WebhookGet";
        public const string WebhookCreate = "dbo.Purchase_WebhookCreate";
        public const string PaymentGetGateway = "dbo.Purchase_PaymentGetGateway";
        public const string PaymentCandidates = "dbo.Purchase_PaymentCandidates";
        public const string PaymentChecked = "dbo.Purchase_PaymentChecked";
    }

    public static class Operations
    {
        public const string IndexReadiness = "dbo.System_IndexReadiness";
        public const string SchemaReadiness = "dbo.System_SchemaReadiness";
        public const string ShopReadiness = "dbo.Shop_Readiness";
    }

    public static class Shipments
    {
        public const string Get = "dbo.ShipmentTracking_Get";
        public const string Create = "dbo.ShipmentTracking_Create";
        public const string Update = "dbo.ShipmentTracking_Update";
    }

    public static class Returns
    {
        public const string History = "dbo.Return_History";
        public const string HistoryCreate = "dbo.Return_HistoryCreate";
        public const string PolicyGet = "dbo.Return_PolicyGet";
        public const string PolicyCreate = "dbo.Return_PolicyCreate";
        public const string PolicyUpdate = "dbo.Return_PolicyUpdate";
        public const string Items = "dbo.Return_Items";
        public const string ByOrder = "dbo.Return_ByOrder";
        public const string ByShop = "dbo.Return_ByShop";
        public const string Get = "dbo.Return_Get";
        public const string Create = "dbo.Return_Create";
        public const string Update = "dbo.Return_Update";
    }

    public static class Orders
    {
        public const string Search = "dbo.Order_Search";
        public const string GetByUser = "dbo.Order_GetByUser";
        public const string GetById = "dbo.Order_GetById";
        public const string GetShopOrders = "dbo.Order_GetShopOrders";
        public const string GetShopOrdersByOrderId = "dbo.Order_GetShopOrdersByOrderId";
        public const string GetItemsByShopOrderId = "dbo.OrderItem_GetByShopOrderId";
        public const string GetStockLinesByOrderId = "dbo.Order_GetStockLinesByOrderId";
        public const string GetStockLinesByShopOrderId = "dbo.Order_GetStockLinesByShopOrderId";
        public const string Create = "dbo.Order_Create";
        public const string CreateShopOrder = "dbo.ShopOrder_Create";
        public const string CreateItem = "dbo.OrderItem_Create";
        public const string CreatePayment = "dbo.Payment_Create";
        public const string GetPaymentByOrderId = "dbo.Payment_GetByOrderId";
        public const string ConfirmCashPayment = "dbo.Payment_ConfirmCash";
        public const string ConfirmRazorpayPayment = "dbo.Payment_ConfirmRazorpay";
        public const string CreateCouponUsage = "dbo.CouponUsage_Create";
        public const string GetShopId = "dbo.ShopOrder_GetShopId";
        public const string UpdateShopStatus = "dbo.ShopOrder_UpdateStatus";
        public const string SetOrderStatus = "dbo.Order_SetStatus";
        public const string SetPaymentStatus = "dbo.Payment_SetStatus";
        public const string SetOrderPaymentStatus = "dbo.Order_SetPaymentStatus";
        public const string AddStatusHistory = "dbo.OrderStatusHistory_Create";
    }

    public static class Refunds
    {
        public const string GetByOrder = "dbo.Refund_GetByOrder";
        public const string GetById = "dbo.Refund_GetById";
        public const string GetPending = "dbo.Refund_GetPending";
        public const string GetReservedAmount = "dbo.Refund_GetReservedAmount";
        public const string GetCompletedAmount = "dbo.Refund_GetCompletedAmount";
        public const string Create = "dbo.Refund_Create";
        public const string Settle = "dbo.Refund_Settle";
    }

    public static class Disputes
    {
        public const string Exists = "dbo.OrderDispute_Exists";
        public const string Create = "dbo.OrderDispute_Create";
        public const string GetPending = "dbo.OrderDispute_GetPending";
        public const string Resolve = "dbo.OrderDispute_Resolve";
    }

    public static class Auditing
    {
        public const string Get = "dbo.AuditLog_Get";
        public const string Create = "dbo.AuditLog_Create";
    }

    public static class Reports
    {
        public const string GetOperations = "dbo.Report_GetOperations";
        public const string GetOperationsMoney = "dbo.Report_GetOperationsMoney";
        public const string GetSlotUtilization = "dbo.Report_GetSlotUtilization";
        public const string GetPlatformSales = "dbo.Report_GetPlatformSales";
        public const string GetShopSales = "dbo.Report_GetShopSales";
        public const string GetPopularProducts = "dbo.Report_GetPopularProducts";
    }

    public static class Reviews
    {
        public const string GetById = "dbo.Review_GetById";
        public const string GetByProduct = "dbo.Review_GetByProduct";
        public const string GetByOrderItem = "dbo.Review_GetByOrderItem";
        public const string CanReviewOrderItem = "dbo.Review_CanReviewOrderItem";
        public const string Create = "dbo.Review_Create";
        public const string Update = "dbo.Review_Update";
        public const string SetPublished = "dbo.Review_SetPublished";
        public const string SoftDelete = "dbo.Review_SoftDelete";
        public const string ReportExists = "dbo.ReviewReport_Exists";
        public const string ReportCreate = "dbo.ReviewReport_Create";
        public const string ReportGetPending = "dbo.ReviewReport_GetPending";
        public const string ReportResolve = "dbo.ReviewReport_Resolve";
    }

    public static class Notifications
    {
        public const string GetByUser = "dbo.Notification_GetByUser";
        public const string MarkRead = "dbo.Notification_MarkRead";
        public const string SoftDelete = "dbo.Notification_SoftDelete";
    }

    public static class Coupons
    {
        public const string GetOfferCandidates = "dbo.Coupon_GetOfferCandidates";
        public const string GetAll = "dbo.Coupon_GetAll";
        public const string GetById = "dbo.Coupon_GetById";
        public const string GetByCode = "dbo.Coupon_GetByCode";
        public const string Create = "dbo.Coupon_Create";
        public const string Update = "dbo.Coupon_Update";
        public const string SoftDelete = "dbo.Coupon_SoftDelete";
    }

    public static class Marketplace
    {
        public const string ShopMembershipSearchCandidates = "dbo.ShopMembership_SearchCandidates";
        public const string ShopGetApproved = "dbo.Shop_GetApproved";
        public const string ShopGetManaged = "dbo.Shop_GetManaged";
        public const string ShopGetById = "dbo.Shop_GetById";
        public const string ShopGetBySlug = "dbo.Shop_GetBySlug";
        public const string ShopCanManage = "dbo.Shop_CanManage";
        public const string ShopCanManageMemberships = "dbo.Shop_CanManageMemberships";
        public const string ShopCreate = "dbo.Shop_Create";
        public const string ShopUpdate = "dbo.Shop_Update";
        public const string ShopSetStatus = "dbo.Shop_SetStatus";
        public const string ShopSetPlatformFee = "dbo.Shop_SetPlatformFee";
        public const string ShopSoftDelete = "dbo.Shop_SoftDelete";
        public const string ShopBranchGetPublic = "dbo.ShopBranch_GetPublic";
        public const string ShopBranchGetById = "dbo.ShopBranch_GetById";
        public const string ShopBranchCreate = "dbo.ShopBranch_Create";
        public const string ShopBranchUpdate = "dbo.ShopBranch_Update";
        public const string ShopBranchSoftDelete = "dbo.ShopBranch_SoftDelete";
        public const string ShopMembershipGetByShop = "dbo.ShopMembership_GetByShop";
        public const string ShopMembershipGetById = "dbo.ShopMembership_GetById";
        public const string ShopMembershipExists = "dbo.ShopMembership_Exists";
        public const string ShopMembershipCreate = "dbo.ShopMembership_Create";
        public const string ShopMembershipUpdate = "dbo.ShopMembership_Update";
        public const string ShopMembershipSoftDelete = "dbo.ShopMembership_SoftDelete";
        public const string DeliveryZoneGetByPostalCode = "dbo.DeliveryZone_GetByPostalCode";
        public const string DeliveryZoneGetByBranch = "dbo.DeliveryZone_GetByBranch";
        public const string DeliveryZoneGetById = "dbo.DeliveryZone_GetById";
        public const string DeliveryZoneCreate = "dbo.DeliveryZone_Create";
        public const string DeliveryZoneUpdate = "dbo.DeliveryZone_Update";
        public const string DeliveryZoneSoftDelete = "dbo.DeliveryZone_SoftDelete";
        public const string DeliverySlotGetByBranch = "dbo.DeliverySlot_GetByBranch";
        public const string DeliverySlotGetAvailability = "dbo.DeliverySlot_GetAvailability";
        public const string DeliverySlotGetById = "dbo.DeliverySlot_GetById";
        public const string DeliverySlotCreate = "dbo.DeliverySlot_Create";
        public const string DeliverySlotUpdate = "dbo.DeliverySlot_Update";
        public const string DeliverySlotSoftDelete = "dbo.DeliverySlot_SoftDelete";
    }

    public static class Shopping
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
}

