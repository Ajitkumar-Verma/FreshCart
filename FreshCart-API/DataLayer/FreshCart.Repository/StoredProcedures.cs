namespace FreshCart.Repository;

/// <summary>Canonical names of stored procedures, grouped by domain.</summary>
public static class StoredProcedures
{
    // Account Security procedures
    public const string AccountSecurityConfirmEmail = "dbo.Account_ConfirmEmail";
    public const string AccountSecuritySessions = "dbo.Account_Sessions";
    public const string AccountSecuritySessionActive = "dbo.Account_SessionActive";
    public const string AccountSecurityRevokeSessions = "dbo.Account_RevokeSessions";

    // Auditing procedures
    public const string AuditingGet = "dbo.AuditLog_Get";
    public const string AuditingGetPage = "dbo.AuditLog_GetPage";
    public const string AuditingCreate = "dbo.AuditLog_Create";

    // Auth procedures
    public const string AuthUserPictureGet = "dbo.Auth_UserPictureGet";
    public const string AuthUserPictureSet = "dbo.Auth_UserPictureSet";
    public const string AuthUserPasswordUpdate = "dbo.Auth_UserPasswordUpdate";
    public const string AuthRefreshTokenRevokeAll = "dbo.Auth_RefreshTokenRevokeAll";
    public const string AuthRefreshTokenGetActive = "dbo.Auth_RefreshTokenGetActive";
    public const string AuthRefreshTokenCreate = "dbo.Auth_RefreshTokenCreate";
    public const string AuthRefreshTokenRevoke = "dbo.Auth_RefreshTokenRevoke";
    public const string AuthUserGetByEmail = "dbo.Auth_UserGetByEmail";
    public const string AuthUserGetById = "dbo.Auth_UserGetById";
    public const string AuthUserGetAccountById = "dbo.Auth_UserGetAccountById";
    public const string AuthUserGetRoles = "dbo.Auth_UserGetRoles";
    public const string AuthRoleGetByNormalizedName = "dbo.Auth_RoleGetByNormalizedName";
    public const string AuthUserHasActiveRole = "dbo.Auth_UserHasActiveRole";
    public const string AuthUserCreate = "dbo.Auth_UserCreate";
    public const string AuthUserRoleCreate = "dbo.Auth_UserRoleCreate";
    public const string AuthUserRoleGet = "dbo.Auth_UserRoleGet";
    public const string AuthUserRoleRestore = "dbo.Auth_UserRoleRestore";
    public const string AuthUserGetAll = "dbo.Auth_UserGetAll";
    public const string AuthUserGetPage = "dbo.Auth_UserGetPage";
    public const string AuthUserGetRoleAssignments = "dbo.Auth_UserGetRoleAssignments";
    public const string AuthUserGetActiveRoleUserCount = "dbo.Auth_UserGetActiveRoleUserCount";
    public const string AuthUserUpdate = "dbo.Auth_UserUpdate";
    public const string AuthUserSoftDelete = "dbo.Auth_UserSoftDelete";

    // Catalog procedures
    public const string CatalogCategoryGetAll = "dbo.Category_GetAll";
    public const string CatalogCategoryGetAllForManagement = "dbo.Category_GetAllForManagement";
    public const string CatalogCategoryGetManagementPage = "dbo.Category_GetManagementPage";
    public const string CatalogCategoryGetById = "dbo.Category_GetById";
    public const string CatalogCategoryGetByIdForManagement = "dbo.Category_GetByIdForManagement";
    public const string CatalogCategoryGetBySlug = "dbo.Category_GetBySlug";
    public const string CatalogCategoryExists = "dbo.Category_Exists";
    public const string CatalogCategoryCreate = "dbo.Category_Create";
    public const string CatalogCategoryRestore = "dbo.Category_Restore";
    public const string CatalogCategorySetActivation = "dbo.Category_SetActivation";
    public const string CatalogCategoryUpdate = "dbo.Category_Update";
    public const string CatalogCategorySoftDelete = "dbo.Category_SoftDelete";
    public const string CatalogProductGetAvailable = "dbo.Product_GetAvailable";
    public const string CatalogProductGetById = "dbo.Product_GetById";
    public const string CatalogProductGetManagedByShop = "dbo.Product_GetManagedByShop";
    public const string CatalogProductGetManagedPage = "dbo.Product_GetManagedPage";
    public const string CatalogProductGetForManagement = "dbo.Product_GetForManagement";
    public const string CatalogProductGetShopId = "dbo.Product_GetShopId";
    public const string CatalogProductCreate = "dbo.Product_Create";
    public const string CatalogProductVariantCreate = "dbo.ProductVariant_Create";
    public const string CatalogProductVariantSkuExists = "dbo.ProductVariant_SkuExists";
    public const string CatalogProductPriceHistoryCreate = "dbo.ProductPriceHistory_Create";
    public const string CatalogProductUpdate = "dbo.Product_Update";
    public const string CatalogProductSoftDelete = "dbo.Product_SoftDelete";
    public const string CatalogProductVariantGetAll = "dbo.ProductVariant_GetAll";
    public const string CatalogProductVariantGetForManagement = "dbo.ProductVariant_GetForManagement";
    public const string CatalogProductVariantGetById = "dbo.ProductVariant_GetById";
    public const string CatalogProductVariantGetProductId = "dbo.ProductVariant_GetProductId";
    public const string CatalogProductVariantClearDefault = "dbo.ProductVariant_ClearDefault";
    public const string CatalogProductVariantUpdate = "dbo.ProductVariant_Update";
    public const string CatalogProductVariantSoftDelete = "dbo.ProductVariant_SoftDelete";
    public const string CatalogProductImageGetByProduct = "dbo.ProductImage_GetByProduct";
    public const string CatalogProductImageGetById = "dbo.ProductImage_GetById";
    public const string CatalogProductImageCreate = "dbo.ProductImage_Create";
    public const string CatalogProductImageUpdate = "dbo.ProductImage_Update";
    public const string CatalogProductImageSoftDelete = "dbo.ProductImage_SoftDelete";

    // Coupons procedures
    public const string CouponsGetOfferCandidates = "dbo.Coupon_GetOfferCandidates";
    public const string CouponsGetAll = "dbo.Coupon_GetAll";
    public const string CouponsGetPage = "dbo.Coupon_GetPage";
    public const string CouponsGetById = "dbo.Coupon_GetById";
    public const string CouponsGetByCode = "dbo.Coupon_GetByCode";
    public const string CouponsCreate = "dbo.Coupon_Create";
    public const string CouponsUpdate = "dbo.Coupon_Update";
    public const string CouponsSoftDelete = "dbo.Coupon_SoftDelete";

    // Disputes procedures
    public const string DisputesExists = "dbo.OrderDispute_Exists";
    public const string DisputesCreate = "dbo.OrderDispute_Create";
    public const string DisputesGetPending = "dbo.OrderDispute_GetPending";
    public const string DisputesResolve = "dbo.OrderDispute_Resolve";
    public const string DisputesGetById = "dbo.OrderDispute_GetById";

    // Inventory procedures
    public const string InventorySetReorderLevel = "dbo.Inventory_SetReorderLevel";
    public const string InventoryUpdateQuantity = "dbo.Inventory_UpdateQuantity";
    public const string InventoryCreateStockMovement = "dbo.StockMovement_Create";
    public const string InventoryGetByShop = "dbo.Inventory_GetByShop";
    public const string InventoryGetPage = "dbo.Inventory_GetPage";
    public const string InventoryGetLowStockByShop = "dbo.Inventory_GetLowStockByShop";
    public const string InventoryGetLowStockPage = "dbo.Inventory_GetLowStockPage";
    public const string InventoryGetById = "dbo.Inventory_GetById";
    public const string InventoryGetByBranchAndVariant = "dbo.Inventory_GetByBranchAndVariant";
    public const string InventoryCreate = "dbo.Inventory_Create";

    // Listing procedures
    public const string ListingOrders = "dbo.Browse_Orders";
    public const string ListingMine = "dbo.Browse_Mine";
    public const string ListingProducts = "dbo.Browse_Products";
    public const string ListingCandidates = "dbo.Browse_Candidates";
    public const string ShopOrderGetPage = "dbo.ShopOrder_GetPage";
    public const string OrderEmailGetPage = "dbo.OrderEmail_GetPage";
    public const string RefundGetPendingPage = "dbo.Refund_GetPendingPage";
    public const string DisputeGetPendingPage = "dbo.OrderDispute_GetPendingPage";
    public const string ReturnGetShopPage = "dbo.Return_GetShopPage";
    public const string SupportGetShopPage = "dbo.Support_GetShopPage";

    // Loyalty procedures
    public const string LoyaltyBalance = "dbo.Loyalty_Balance";
    public const string LoyaltyLedger = "dbo.Loyalty_Ledger";
    public const string LoyaltyLedgerGetPage = "dbo.Loyalty_LedgerGetPage";
    public const string LoyaltyAppend = "dbo.Loyalty_Append";
    public const string LoyaltyTrack = "dbo.Loyalty_Track";
    public const string LoyaltyDue = "dbo.Loyalty_GetDue";
    public const string LoyaltyState = "dbo.Loyalty_OrderState";
    public const string LoyaltyNextCheck = "dbo.Loyalty_SetNextCheck";
    public const string LoyaltyShopGet = "dbo.Loyalty_ShopGet";
    public const string LoyaltyShopCreate = "dbo.Loyalty_ShopCreate";
    public const string LoyaltyShopUpdate = "dbo.Loyalty_ShopUpdate";

    // Marketplace procedures
    public const string MarketplaceShopMembershipSearchCandidates = "dbo.ShopMembership_SearchCandidates";
    public const string MarketplaceShopGetApproved = "dbo.Shop_GetApproved";
    public const string MarketplaceShopGetApprovedPage = "dbo.Shop_GetApprovedPage";
    public const string MarketplaceShopGetManaged = "dbo.Shop_GetManaged";
    public const string MarketplaceShopGetManagedPage = "dbo.Shop_GetManagedPage";
    public const string MarketplaceShopGetById = "dbo.Shop_GetById";
    public const string MarketplaceShopGetBySlug = "dbo.Shop_GetBySlug";
    public const string MarketplaceShopCanManage = "dbo.Shop_CanManage";
    public const string MarketplaceShopCanManageMemberships = "dbo.Shop_CanManageMemberships";
    public const string MarketplaceShopCreate = "dbo.Shop_Create";
    public const string MarketplaceShopUpdate = "dbo.Shop_Update";
    public const string MarketplaceShopSetStatus = "dbo.Shop_SetStatus";
    public const string MarketplaceShopSetPlatformFee = "dbo.Shop_SetPlatformFee";
    public const string MarketplaceShopSoftDelete = "dbo.Shop_SoftDelete";
    public const string MarketplaceShopBranchGetPublic = "dbo.ShopBranch_GetPublic";
    public const string MarketplaceShopBranchGetManagedPage = "dbo.ShopBranch_GetManagedPage";
    public const string MarketplaceShopBranchGetById = "dbo.ShopBranch_GetById";
    public const string MarketplaceShopBranchCreate = "dbo.ShopBranch_Create";
    public const string MarketplaceShopBranchUpdate = "dbo.ShopBranch_Update";
    public const string MarketplaceShopBranchSoftDelete = "dbo.ShopBranch_SoftDelete";
    public const string MarketplaceShopMembershipGetByShop = "dbo.ShopMembership_GetByShop";
    public const string MarketplaceShopMembershipGetPage = "dbo.ShopMembership_GetPage";
    public const string MarketplaceShopMembershipGetById = "dbo.ShopMembership_GetById";
    public const string MarketplaceShopMembershipExists = "dbo.ShopMembership_Exists";
    public const string MarketplaceShopMembershipCreate = "dbo.ShopMembership_Create";
    public const string MarketplaceShopMembershipUpdate = "dbo.ShopMembership_Update";
    public const string MarketplaceShopMembershipSoftDelete = "dbo.ShopMembership_SoftDelete";
    public const string MarketplaceDeliveryZoneGetByPostalCode = "dbo.DeliveryZone_GetByPostalCode";
    public const string MarketplaceDeliveryZoneGetByBranch = "dbo.DeliveryZone_GetByBranch";
    public const string MarketplaceDeliveryZoneGetPage = "dbo.DeliveryZone_GetPage";
    public const string MarketplaceDeliveryZoneGetById = "dbo.DeliveryZone_GetById";
    public const string MarketplaceDeliveryZoneCreate = "dbo.DeliveryZone_Create";
    public const string MarketplaceDeliveryZoneUpdate = "dbo.DeliveryZone_Update";
    public const string MarketplaceDeliveryZoneSoftDelete = "dbo.DeliveryZone_SoftDelete";
    public const string MarketplaceDeliverySlotGetByBranch = "dbo.DeliverySlot_GetByBranch";
    public const string MarketplaceDeliverySlotGetPage = "dbo.DeliverySlot_GetPage";
    public const string MarketplaceDeliverySlotGetAvailability = "dbo.DeliverySlot_GetAvailability";
    public const string MarketplaceDeliverySlotGetById = "dbo.DeliverySlot_GetById";
    public const string MarketplaceDeliverySlotCreate = "dbo.DeliverySlot_Create";
    public const string MarketplaceDeliverySlotUpdate = "dbo.DeliverySlot_Update";
    public const string MarketplaceDeliverySlotSoftDelete = "dbo.DeliverySlot_SoftDelete";

    // Notifications procedures
    public const string NotificationsGetByUser = "dbo.Notification_GetByUser";
    public const string NotificationsGetPage = "dbo.Notification_GetPage";
    public const string NotificationsMarkRead = "dbo.Notification_MarkRead";
    public const string NotificationsGetById = "dbo.Notification_GetById";
    public const string NotificationsSoftDelete = "dbo.Notification_SoftDelete";

    // Operations procedures
    public const string OperationsIndexReadiness = "dbo.System_IndexReadiness";
    public const string OperationsSchemaReadiness = "dbo.System_SchemaReadiness";
    public const string OperationsShopReadiness = "dbo.Shop_Readiness";

    // Order Documents procedures
    public const string OrderDocumentsDocumentGet = "dbo.OrderDocument_Get";
    public const string OrderDocumentsDocumentCreate = "dbo.OrderDocument_Create";
    public const string OrderDocumentsRecipientGet = "dbo.OrderRecipient_Get";
    public const string OrderDocumentsTimelineGet = "dbo.OrderTimeline_Get";

    // Order Emails procedures
    public const string OrderEmailsCreate = "dbo.OrderEmail_Create";
    public const string OrderEmailsCreateInbox = "dbo.Notification_Create";
    public const string OrderEmailsClaim = "dbo.OrderEmail_Claim";
    public const string OrderEmailsGetClaimed = "dbo.OrderEmail_GetClaimed";
    public const string OrderEmailsComplete = "dbo.OrderEmail_Complete";
    public const string OrderEmailsGetRecent = "dbo.OrderEmail_GetRecent";
    public const string OrderEmailsRetryFailed = "dbo.OrderEmail_RetryFailed";

    // Order Revisions procedures
    public const string OrderRevisionsProposalCreate = "dbo.Substitution_Create";
    public const string OrderRevisionsProposalList = "dbo.Substitution_List";
    public const string OrderRevisionsProposalDecide = "dbo.Substitution_Decide";
    public const string OrderRevisionsGetVersion = "dbo.OrderDocument_GetVersion";
    public const string OrderRevisionsReceiptCreate = "dbo.OrderBalanceReceipt_Create";
    public const string OrderRevisionsReceiptTotal = "dbo.OrderBalanceReceipt_Total";
    public const string OrderRevisionsCreate = "dbo.OrderRevision_Create";
    public const string OrderRevisionsTotals = "dbo.Order_ReviseTotals";
    public const string OrderRevisionsItem = "dbo.OrderItem_Revise";
    public const string OrderRevisionsPendingCash = "dbo.Payment_RevisePendingCash";

    // Orders procedures
    public const string OrdersSearch = "dbo.Order_Search";
    public const string OrdersGetByUser = "dbo.Order_GetByUser";
    public const string OrdersGetById = "dbo.Order_GetById";
    public const string OrdersGetShopOrders = "dbo.Order_GetShopOrders";
    public const string OrdersGetShopOrdersByOrderId = "dbo.Order_GetShopOrdersByOrderId";
    public const string OrdersGetItemsByShopOrderId = "dbo.OrderItem_GetByShopOrderId";
    public const string OrdersGetStockLinesByOrderId = "dbo.Order_GetStockLinesByOrderId";
    public const string OrdersGetStockLinesByShopOrderId = "dbo.Order_GetStockLinesByShopOrderId";
    public const string OrdersCreate = "dbo.Order_Create";
    public const string OrdersCreateShopOrder = "dbo.ShopOrder_Create";
    public const string OrdersCreateItem = "dbo.OrderItem_Create";
    public const string OrdersCreatePayment = "dbo.Payment_Create";
    public const string OrdersGetPaymentByOrderId = "dbo.Payment_GetByOrderId";
    public const string OrdersConfirmCashPayment = "dbo.Payment_ConfirmCash";
    public const string OrdersConfirmRazorpayPayment = "dbo.Payment_ConfirmRazorpay";
    public const string OrdersCreateCouponUsage = "dbo.CouponUsage_Create";
    public const string OrdersGetShopId = "dbo.ShopOrder_GetShopId";
    public const string OrdersUpdateShopStatus = "dbo.ShopOrder_UpdateStatus";
    public const string OrdersSetOrderStatus = "dbo.Order_SetStatus";
    public const string OrdersSetPaymentStatus = "dbo.Payment_SetStatus";
    public const string OrdersSetOrderPaymentStatus = "dbo.Order_SetPaymentStatus";
    public const string OrdersAddStatusHistory = "dbo.OrderStatusHistory_Create";

    // Product Alerts procedures
    public const string ProductAlertsGetMine = "dbo.ProductAlert_GetMine";
    public const string ProductAlertsGetState = "dbo.ProductAlert_GetState";
    public const string ProductAlertsGetDue = "dbo.ProductAlert_GetDue";
    public const string ProductAlertsCreate = "dbo.ProductAlert_Create";
    public const string ProductAlertsUpdate = "dbo.ProductAlert_Update";
    public const string ProductAlertsDelete = "dbo.ProductAlert_Delete";
    public const string ProductAlertsDeleteAll = "dbo.ProductAlert_DeleteAll";
    public const string ProductAlertsObserve = "dbo.ProductAlert_Observe";
    public const string ProductAlertsNotify = "dbo.Notification_CreateProductAlert";

    // Purchase Reliability procedures
    public const string PurchaseReliabilityOrderOwner = "dbo.Purchase_OrderOwner";
    public const string PurchaseReliabilityAttemptGet = "dbo.Purchase_AttemptGet";
    public const string PurchaseReliabilityAttemptCreate = "dbo.Purchase_AttemptCreate";
    public const string PurchaseReliabilityAttemptAcquire = "dbo.Purchase_AttemptAcquire";
    public const string PurchaseReliabilityAttemptSetState = "dbo.Purchase_AttemptSetState";
    public const string PurchaseReliabilityWebhookGet = "dbo.Purchase_WebhookGet";
    public const string PurchaseReliabilityWebhookCreate = "dbo.Purchase_WebhookCreate";
    public const string PurchaseReliabilityPaymentGetGateway = "dbo.Purchase_PaymentGetGateway";
    public const string PurchaseReliabilityPaymentCandidates = "dbo.Purchase_PaymentCandidates";
    public const string PurchaseReliabilityPaymentChecked = "dbo.Purchase_PaymentChecked";

    // Refunds procedures
    public const string RefundsGetByOrder = "dbo.Refund_GetByOrder";
    public const string RefundsGetById = "dbo.Refund_GetById";
    public const string RefundsGetPending = "dbo.Refund_GetPending";
    public const string RefundsGetReservedAmount = "dbo.Refund_GetReservedAmount";
    public const string RefundsGetCompletedAmount = "dbo.Refund_GetCompletedAmount";
    public const string RefundsCreate = "dbo.Refund_Create";
    public const string RefundsSettle = "dbo.Refund_Settle";

    // Reports procedures
    public const string ReportsGetOperations = "dbo.Report_GetOperations";
    public const string ReportsGetOperationsMoney = "dbo.Report_GetOperationsMoney";
    public const string ReportsGetSlotUtilization = "dbo.Report_GetSlotUtilization";
    public const string ReportsGetPlatformSales = "dbo.Report_GetPlatformSales";
    public const string ReportsGetShopSales = "dbo.Report_GetShopSales";
    public const string ReportsGetPopularProducts = "dbo.Report_GetPopularProducts";

    // Returns procedures
    public const string ReturnsHistory = "dbo.Return_History";
    public const string ReturnsHistoryCreate = "dbo.Return_HistoryCreate";
    public const string ReturnsPolicyGet = "dbo.Return_PolicyGet";
    public const string ReturnsPolicyCreate = "dbo.Return_PolicyCreate";
    public const string ReturnsPolicyUpdate = "dbo.Return_PolicyUpdate";
    public const string ReturnsItems = "dbo.Return_Items";
    public const string ReturnsByOrder = "dbo.Return_ByOrder";
    public const string ReturnsByShop = "dbo.Return_ByShop";
    public const string ReturnsGet = "dbo.Return_Get";
    public const string ReturnsCreate = "dbo.Return_Create";
    public const string ReturnsUpdate = "dbo.Return_Update";

    // Reviews procedures
    public const string ReviewsGetById = "dbo.Review_GetById";
    public const string ReviewsGetByProduct = "dbo.Review_GetByProduct";
    public const string ReviewsGetPage = "dbo.Review_GetPage";
    public const string ReviewsGetSummary = "dbo.Review_GetSummary";
    public const string ReviewsGetByOrderItem = "dbo.Review_GetByOrderItem";
    public const string ReviewsCanReviewOrderItem = "dbo.Review_CanReviewOrderItem";
    public const string ReviewsCreate = "dbo.Review_Create";
    public const string ReviewsUpdate = "dbo.Review_Update";
    public const string ReviewsSetPublished = "dbo.Review_SetPublished";
    public const string ReviewsSoftDelete = "dbo.Review_SoftDelete";
    public const string ReviewsReportExists = "dbo.ReviewReport_Exists";
    public const string ReviewsReportCreate = "dbo.ReviewReport_Create";
    public const string ReviewsReportGetPending = "dbo.ReviewReport_GetPending";
    public const string ReviewsReportGetPendingPage = "dbo.ReviewReport_GetPendingPage";
    public const string ReviewsReportResolve = "dbo.ReviewReport_Resolve";
    public const string ReviewsGetReportById = "dbo.ReviewReport_GetById";

    // Shipments procedures
    public const string ShipmentsGet = "dbo.ShipmentTracking_Get";
    public const string ShipmentsCreate = "dbo.ShipmentTracking_Create";
    public const string ShipmentsUpdate = "dbo.ShipmentTracking_Update";

    // Shopping procedures
    public const string ShoppingAddressGetAll = "dbo.Address_GetAll";
    public const string ShoppingAddressGetPage = "dbo.Address_GetPage";
    public const string ShoppingAddressGetById = "dbo.Address_GetById";
    public const string ShoppingAddressCreate = "dbo.Address_Create";
    public const string ShoppingAddressUpdate = "dbo.Address_Update";
    public const string ShoppingAddressSetDefault = "dbo.Address_SetDefault";
    public const string ShoppingAddressSoftDelete = "dbo.Address_SoftDelete";
    public const string ShoppingCartGetByUser = "dbo.Cart_GetByUser";
    public const string ShoppingCartCreate = "dbo.Cart_Create";
    public const string ShoppingCartItemGetAll = "dbo.CartItem_GetAll";
    public const string ShoppingCartItemGetByVariant = "dbo.CartItem_GetByVariant";
    public const string ShoppingCartItemCreate = "dbo.CartItem_Create";
    public const string ShoppingCartItemUpdate = "dbo.CartItem_Update";
    public const string ShoppingCartItemSoftDelete = "dbo.CartItem_SoftDelete";
    public const string ShoppingWishlistGetAll = "dbo.Wishlist_GetAll";
    public const string ShoppingWishlistGetPage = "dbo.Wishlist_GetPage";
    public const string ShoppingWishlistSetReminder = "dbo.Wishlist_SetReminder";
    public const string ShoppingWishlistGetById = "dbo.Wishlist_GetById";
    public const string ShoppingWishlistGetByName = "dbo.Wishlist_GetByName";
    public const string ShoppingWishlistCreate = "dbo.Wishlist_Create";
    public const string ShoppingWishlistUpdate = "dbo.Wishlist_Update";
    public const string ShoppingWishlistSoftDelete = "dbo.Wishlist_SoftDelete";
    public const string ShoppingWishlistItemGetAll = "dbo.WishlistItem_GetAll";
    public const string ShoppingWishlistItemGetPage = "dbo.WishlistItem_GetPage";
    public const string ShoppingWishlistItemGetId = "dbo.WishlistItem_GetId";
    public const string ShoppingWishlistItemCreate = "dbo.WishlistItem_Create";
    public const string ShoppingWishlistItemRestore = "dbo.WishlistItem_Restore";
    public const string ShoppingWishlistItemSoftDelete = "dbo.WishlistItem_SoftDelete";
    public const string ShoppingWishlistItemUpdateQuantity = "dbo.WishlistItem_UpdateQuantity";

    // Shopping Suggestions procedures
    public const string ShoppingSuggestionsGet = "dbo.ShoppingPreference_Get";
    public const string ShoppingSuggestionsCreate = "dbo.ShoppingPreference_Create";
    public const string ShoppingSuggestionsUpdate = "dbo.ShoppingPreference_Update";
    public const string ShoppingSuggestionsDelete = "dbo.ShoppingPreference_Delete";
    public const string ShoppingSuggestionsSuggest = "dbo.ShoppingSuggestion_Get";

    // Support procedures
    public const string SupportResolveQuality = "dbo.Support_ResolveQuality";
    public const string SupportGet = "dbo.Support_Get";
    public const string SupportByOrder = "dbo.Support_ByOrder";
    public const string SupportByShop = "dbo.Support_ByShop";
    public const string SupportCreate = "dbo.Support_Create";
    public const string SupportStatus = "dbo.Support_Status";
    public const string SupportMessages = "dbo.Support_Messages";
    public const string SupportMessageCreate = "dbo.Support_MessageCreate";
    public const string SupportAttachments = "dbo.Support_Attachments";
    public const string SupportAttachmentGet = "dbo.Support_AttachmentGet";
    public const string SupportAttachmentCreate = "dbo.Support_AttachmentCreate";

    // Tax procedures
    public const string TaxProductGet = "dbo.ProductTax_Get";
    public const string TaxProductGetByVariant = "dbo.ProductTax_GetByVariant";
    public const string TaxProductCreate = "dbo.ProductTax_Create";
    public const string TaxProductUpdate = "dbo.ProductTax_Update";
    public const string TaxBranchGet = "dbo.BranchTax_Get";
    public const string TaxBranchCreate = "dbo.BranchTax_Create";
    public const string TaxBranchUpdate = "dbo.BranchTax_Update";
}
