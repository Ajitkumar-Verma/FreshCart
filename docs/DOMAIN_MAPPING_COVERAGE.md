# Domain mapping coverage

All 300 registered mappings are defined in the single [ProfileMapper](../BusinessLayer/FreshCart.Service/Mapping/ProfileMapper.cs). The profile uses AutoMapper CreateMap/ForMember syntax and the project namespace aliases. There are no compatibility type aliases, Dto/Entity class suffixes or per-domain profile classes.

HTTP request → input DTO → authorized application workflow → entity/read model → application DTO → public response. Route-only writes keep their existing URLs and bind operation-specific request classes. Services own IDs, permissions, pricing and transactions. DTOs and persistence models do not contain response-layer property types.

The source inventory contains 100 persistence/read-model classes, 183 application/input DTO classes, 79 public response classes and 123 operation request classes. Thirty writes gained route request/input contracts. The additional internal UserRoleState read model supports role restoration without exposing it as a response. Empty-body operations do not need artificial input classes. Technical gateway payloads, binary documents and multipart file binding retain the transport types their protocol requires.

| Domain | Explicit mappings |
| --- | ---: |
| Auditing | 2 |
| Auth | 28 |
| Catalog | 30 |
| Inventory | 5 |
| Marketplace | 37 |
| Notifications | 7 |
| Operations | 6 |
| Orders | 88 |
| Reports | 12 |
| Reviews | 8 |
| Shopping | 47 |
| Support | 12 |
| Tax | 16 |
| Validation | 2 |

Use DTOs, Entities, GetDTOs, PostDTOs, PutDTOs, DeleteDTOs and ResponseDTOs aliases only when needed by a file. See [coding standards](CODING_STANDARDS.md) for validation constants, Windows line endings, property spacing and XML documentation rules.

## Verification

The API build passed with zero warnings/errors. All 300 AutoMapper registrations validated, compiled and executed; 285 request/read/response projections were compared. ASP.NET bound all 30 route request classes and preserved their identifiers. OpenAPI generated 207 operations with matching camel-case path parameter names. A source audit of 814 C# files found no class/file, property-spacing, method-body, XML documentation or line-ending issues. In-memory checks execute each map with populated values, compare request/read/response fields including nested collections and paging, verify normalization and trusted IDs, reject an unregistered account reverse mapping, check public response fields and validate English/French resource messages and decimal bounds. No test files, API workers, live database changes or emails are part of these checks. Frontend and database projects are unchanged by this contract refactor.

AutoMapper 16.3.0 targets .NET 8. Configure its required license outside source control through AUTOMAPPER_LICENSE_KEY. [Official licensing guidance](https://docs.automapper.io/en/stable/License-configuration.html).

## Auditing

| Source | Destination |
| --- | --- |
| Entities.Auditing.AuditLogEntry | DTOs.Auditing.AuditLogEntry |
| DTOs.Auditing.AuditLogEntry | ResponseDTOs.Get.Auditing.AuditLogEntryResponse |

## Auth

| Source | Destination |
| --- | --- |
| DTOs.Auth.Authentication | ResponseDTOs.Get.Auth.AuthResponse |
| Entities.Auth.ManagedUserRecord | DTOs.Auth.ManagedUser |
| DTOs.Auth.ManagedUser | ResponseDTOs.Get.Auth.ManagedUserResponse |
| Entities.Auth.EmailVerificationStatus | DTOs.Auth.EmailVerificationStatus |
| DTOs.Auth.EmailVerificationStatus | ResponseDTOs.Get.Auth.EmailVerificationStatusResponse |
| Entities.Auth.VerificationSendResult | DTOs.Auth.VerificationSendResult |
| DTOs.Auth.VerificationSendResult | ResponseDTOs.Get.Auth.VerificationSendResultResponse |
| Entities.Auth.VerificationResult | DTOs.Auth.VerificationResult |
| DTOs.Auth.VerificationResult | ResponseDTOs.Get.Auth.VerificationResultResponse |
| Entities.Auth.AccountSession | DTOs.Auth.AccountSession |
| DTOs.Auth.AccountSession | ResponseDTOs.Get.Auth.AccountSessionResponse |
| Entities.Auth.SessionRevocationResult | DTOs.Auth.SessionRevocationResult |
| DTOs.Auth.SessionRevocationResult | ResponseDTOs.Get.Auth.SessionRevocationResultResponse |
| PutDTOs.Auth.UpdateProfileRequest | DTOs.Auth.UserProfileInput |
| PostDTOs.Auth.VerifyEmailRequest | DTOs.Auth.VerifyEmailInput |
| PostDTOs.Auth.ForgotPasswordRequest | DTOs.Auth.ForgotPasswordInput |
| PostDTOs.Auth.ResetPasswordRequest | DTOs.Auth.ResetPasswordInput |
| PostDTOs.Auth.ChangePasswordRequest | DTOs.Auth.ChangePasswordInput |
| PostDTOs.Auth.RegisterRequest | DTOs.Auth.RegisterInput |
| PostDTOs.Auth.LoginRequest | DTOs.Auth.LoginInput |
| PostDTOs.Auth.RefreshTokenRequest | DTOs.Auth.RefreshTokenInput |
| PostDTOs.Auth.CreateSuperUserRequest | DTOs.Auth.CreateSuperUserInput |
| PostDTOs.Auth.BootstrapSuperUserRequest | DTOs.Auth.CreateSuperUserInput |
| PostDTOs.Auth.CreateManagedUserRequest | DTOs.Auth.CreateManagedUserInput |
| PutDTOs.Auth.UpdateManagedUserRequest | DTOs.Auth.UpdateManagedUserInput |
| DeleteDTOs.Auth.AccountRevokeSessionRequest | DTOs.Auth.AccountRevokeSessionInput |
| PutDTOs.Auth.UserEnableShopDeskRequest | DTOs.Auth.UserEnableShopDeskInput |
| DeleteDTOs.Auth.DeleteUserRequest | DTOs.Auth.DeleteUserInput |

## Catalog

| Source | Destination |
| --- | --- |
| Entities.Catalog.Product | DTOs.Catalog.Product |
| DTOs.Catalog.Product | ResponseDTOs.Get.Catalog.ProductResponse |
| Entities.Catalog.Category | DTOs.Catalog.Category |
| DTOs.Catalog.Category | ResponseDTOs.Get.Catalog.CategoryResponse |
| Entities.Catalog.ProductImage | DTOs.Catalog.ProductImage |
| DTOs.Catalog.ProductImage | ResponseDTOs.Get.Catalog.ProductImageResponse |
| Entities.Catalog.ProductVariant | DTOs.Catalog.ProductVariant |
| DTOs.Catalog.ProductVariant | ResponseDTOs.Get.Catalog.ProductVariantResponse |
| GetDTOs.Catalog.SearchProductsRequest | DTOs.Catalog.ProductPageInput |
| PageResult&lt;Entities.Catalog.Product&gt; | PageResult&lt;DTOs.Catalog.Product&gt; |
| PageResult&lt;DTOs.Catalog.Product&gt; | PageResult&lt;ResponseDTOs.Get.Catalog.ProductResponse&gt; |
| PostDTOs.Catalog.CreateCategoryRequest | DTOs.Catalog.CategoryInput |
| PutDTOs.Catalog.UpdateCategoryRequest | DTOs.Catalog.CategoryInput |
| PutDTOs.Catalog.SetCategoryActivationRequest | DTOs.Catalog.CategoryActivationInput |
| PostDTOs.Catalog.CreateProductImageRequest | DTOs.Catalog.ProductImageInput |
| PutDTOs.Catalog.UpdateProductImageRequest | DTOs.Catalog.ProductImageInput |
| PostDTOs.Catalog.CreateProductRequest | DTOs.Catalog.ProductCreateInput |
| PutDTOs.Catalog.UpdateProductRequest | DTOs.Catalog.ProductUpdateInput |
| PostDTOs.Catalog.CreateProductVariantRequest | DTOs.Catalog.ProductVariantInput |
| PutDTOs.Catalog.UpdateProductVariantRequest | DTOs.Catalog.ProductVariantInput |
| DTOs.Catalog.ProductCreateInput | Entities.Catalog.ProductFreshnessDetails |
| DTOs.Catalog.ProductUpdateInput | Entities.Catalog.ProductFreshnessDetails |
| DTOs.Catalog.ProductVariantInput | Entities.Catalog.ProductVariant |
| DTOs.Catalog.ProductImageInput | Entities.Catalog.ProductImage |
| DTOs.Catalog.CategoryInput | Entities.Catalog.Category |
| DeleteDTOs.Catalog.DeleteProductVariantRequest | DTOs.Catalog.DeleteProductVariantInput |
| DeleteDTOs.Catalog.DeleteProductRequest | DTOs.Catalog.DeleteProductInput |
| DeleteDTOs.Catalog.DeleteProductImageRequest | DTOs.Catalog.DeleteProductImageInput |
| PutDTOs.Catalog.RestoreCategoryRequest | DTOs.Catalog.RestoreCategoryInput |
| DeleteDTOs.Catalog.DeleteCategoryRequest | DTOs.Catalog.DeleteCategoryInput |

## Inventory

| Source | Destination |
| --- | --- |
| Entities.Inventory.InventoryItem | DTOs.Inventory.InventoryItem |
| DTOs.Inventory.InventoryItem | ResponseDTOs.Get.Inventory.InventoryItemResponse |
| PutDTOs.Inventory.SetReorderLevelRequest | DTOs.Inventory.ReorderLevelInput |
| PostDTOs.Inventory.AdjustInventoryRequest | DTOs.Inventory.InventoryAdjustmentInput |
| PostDTOs.Inventory.InventoryCreateRequest | DTOs.Inventory.InventoryCreateInput |

## Marketplace

| Source | Destination |
| --- | --- |
| Entities.Marketplace.ShopMemberCandidate | DTOs.Marketplace.ShopMemberCandidate |
| DTOs.Marketplace.ShopMemberCandidate | ResponseDTOs.Get.Marketplace.ShopMemberCandidateResponse |
| Entities.Marketplace.DeliveryZone | DTOs.Marketplace.DeliveryZone |
| DTOs.Marketplace.DeliveryZone | ResponseDTOs.Get.Marketplace.DeliveryZoneResponse |
| Entities.Marketplace.DeliverySlot | DTOs.Marketplace.DeliverySlot |
| DTOs.Marketplace.DeliverySlot | ResponseDTOs.Get.Marketplace.DeliverySlotResponse |
| Entities.Marketplace.DeliverySlotAvailability | DTOs.Marketplace.DeliverySlotAvailability |
| DTOs.Marketplace.DeliverySlotAvailability | ResponseDTOs.Get.Marketplace.DeliverySlotAvailabilityResponse |
| Entities.Marketplace.ShopBranch | DTOs.Marketplace.ShopBranch |
| DTOs.Marketplace.ShopBranch | ResponseDTOs.Get.Marketplace.ShopBranchResponse |
| Entities.Marketplace.ShopMembership | DTOs.Marketplace.ShopMembership |
| DTOs.Marketplace.ShopMembership | ResponseDTOs.Get.Marketplace.ShopMembershipResponse |
| Entities.Marketplace.Shop | DTOs.Marketplace.Shop |
| DTOs.Marketplace.Shop | ResponseDTOs.Get.Marketplace.ShopResponse |
| PageResult&lt;Entities.Marketplace.ShopMemberCandidate&gt; | PageResult&lt;DTOs.Marketplace.ShopMemberCandidate&gt; |
| PageResult&lt;DTOs.Marketplace.ShopMemberCandidate&gt; | PageResult&lt;ResponseDTOs.Get.Marketplace.ShopMemberCandidateResponse&gt; |
| PostDTOs.Marketplace.CreateDeliveryZoneRequest | DTOs.Marketplace.DeliveryZoneInput |
| PutDTOs.Marketplace.UpdateDeliveryZoneRequest | DTOs.Marketplace.DeliveryZoneInput |
| PostDTOs.Marketplace.CreateDeliverySlotRequest | DTOs.Marketplace.DeliverySlotInput |
| PutDTOs.Marketplace.UpdateDeliverySlotRequest | DTOs.Marketplace.DeliverySlotInput |
| PostDTOs.Marketplace.CreateShopBranchRequest | DTOs.Marketplace.ShopBranchInput |
| PutDTOs.Marketplace.UpdateShopBranchRequest | DTOs.Marketplace.ShopBranchInput |
| PostDTOs.Marketplace.AddShopMembershipRequest | DTOs.Marketplace.ShopMembershipInput |
| PutDTOs.Marketplace.UpdateShopMembershipRequest | DTOs.Marketplace.ShopMembershipInput |
| PostDTOs.Marketplace.CreateShopRequest | DTOs.Marketplace.ShopInput |
| PutDTOs.Marketplace.UpdateShopRequest | DTOs.Marketplace.ShopInput |
| PutDTOs.Marketplace.SetShopStatusRequest | DTOs.Marketplace.ShopStatusInput |
| PutDTOs.Marketplace.SetPlatformFeeRequest | DTOs.Marketplace.PlatformFeeInput |
| DTOs.Marketplace.ShopBranchInput | Entities.Marketplace.ShopBranch |
| DTOs.Marketplace.DeliveryZoneInput | Entities.Marketplace.DeliveryZone |
| DTOs.Marketplace.DeliverySlotInput | Entities.Marketplace.DeliverySlot |
| DTOs.Marketplace.ShopInput | Entities.Marketplace.Shop |
| DeleteDTOs.Marketplace.DeleteShopRequest | DTOs.Marketplace.DeleteShopInput |
| DeleteDTOs.Marketplace.DeleteShopMembershipRequest | DTOs.Marketplace.DeleteShopMembershipInput |
| DeleteDTOs.Marketplace.DeleteShopBranchRequest | DTOs.Marketplace.DeleteShopBranchInput |
| DeleteDTOs.Marketplace.DeleteDeliveryZoneRequest | DTOs.Marketplace.DeleteDeliveryZoneInput |
| DeleteDTOs.Marketplace.DeleteDeliverySlotRequest | DTOs.Marketplace.DeleteDeliverySlotInput |

## Notifications

| Source | Destination |
| --- | --- |
| Entities.Notifications.UserNotification | DTOs.Notifications.UserNotification |
| DTOs.Notifications.UserNotification | ResponseDTOs.Get.Notifications.UserNotificationResponse |
| Entities.Notifications.OrderEmail | DTOs.Notifications.OrderEmail |
| DTOs.Notifications.OrderEmail | ResponseDTOs.Get.Notifications.OrderEmailResponse |
| PostDTOs.Notifications.OrderEmailsRetryRequest | DTOs.Notifications.OrderEmailsRetryInput |
| PutDTOs.Notifications.NotificationMarkReadRequest | DTOs.Notifications.NotificationMarkReadInput |
| DeleteDTOs.Notifications.DeleteNotificationRequest | DTOs.Notifications.DeleteNotificationInput |

## Operations

| Source | Destination |
| --- | --- |
| Entities.Operations.ReadinessReport | DTOs.Operations.ReadinessReport |
| DTOs.Operations.ReadinessReport | ResponseDTOs.Get.Operations.ReadinessReportResponse |
| Entities.Operations.ReadinessCheck | DTOs.Operations.ReadinessCheck |
| DTOs.Operations.ReadinessCheck | ResponseDTOs.Get.Operations.ReadinessCheckResponse |
| Entities.Operations.HealthStatus | DTOs.Operations.HealthStatus |
| DTOs.Operations.HealthStatus | ResponseDTOs.Get.Operations.HealthStatusResponse |

## Orders

| Source | Destination |
| --- | --- |
| Entities.Orders.OrderSummary | DTOs.Orders.OrderSummary |
| DTOs.Orders.OrderSummary | ResponseDTOs.Get.Orders.OrderSummaryResponse |
| Entities.Orders.OrderLookupResult | DTOs.Orders.OrderLookupResult |
| DTOs.Orders.OrderLookupResult | ResponseDTOs.Get.Orders.OrderLookupResultResponse |
| Entities.Orders.OrderDispute | DTOs.Orders.OrderDispute |
| DTOs.Orders.OrderDispute | ResponseDTOs.Get.Orders.OrderDisputeResponse |
| Entities.Orders.OrderDocument | DTOs.Orders.OrderDocument |
| DTOs.Orders.OrderDocument | ResponseDTOs.Get.Orders.OrderDocumentResponse |
| Entities.Orders.OrderShipmentDocument | DTOs.Orders.OrderShipmentDocument |
| DTOs.Orders.OrderShipmentDocument | ResponseDTOs.Get.Orders.OrderShipmentDocumentResponse |
| Entities.Orders.ShipmentTracking | DTOs.Orders.ShipmentTracking |
| DTOs.Orders.ShipmentTracking | ResponseDTOs.Get.Orders.ShipmentTrackingResponse |
| Entities.Orders.OrderItemSummary | DTOs.Orders.OrderItemSummary |
| DTOs.Orders.OrderItemSummary | ResponseDTOs.Get.Orders.OrderItemSummaryResponse |
| Entities.Orders.PaymentRecord | DTOs.Orders.PaymentRecord |
| DTOs.Orders.PaymentRecord | ResponseDTOs.Get.Orders.PaymentRecordResponse |
| Entities.Orders.OrderTimelineEntry | DTOs.Orders.OrderTimelineEntry |
| DTOs.Orders.OrderTimelineEntry | ResponseDTOs.Get.Orders.OrderTimelineEntryResponse |
| Entities.Orders.OrderDetail | DTOs.Orders.OrderDetail |
| DTOs.Orders.OrderDetail | ResponseDTOs.Get.Orders.OrderDetailResponse |
| Entities.Orders.ShopOrderDetail | DTOs.Orders.ShopOrderDetail |
| DTOs.Orders.ShopOrderDetail | ResponseDTOs.Get.Orders.ShopOrderDetailResponse |
| Entities.Orders.ShopOrderSummary | DTOs.Orders.ShopOrderSummary |
| DTOs.Orders.ShopOrderSummary | ResponseDTOs.Get.Orders.ShopOrderSummaryResponse |
| Entities.Orders.ReorderResult | DTOs.Orders.ReorderResult |
| DTOs.Orders.ReorderResult | ResponseDTOs.Get.Orders.ReorderResultResponse |
| Entities.Orders.CheckoutQuote | DTOs.Orders.CheckoutQuote |
| DTOs.Orders.CheckoutQuote | ResponseDTOs.Get.Orders.CheckoutQuoteResponse |
| Entities.Orders.PaymentAvailability | DTOs.Orders.PaymentAvailability |
| DTOs.Orders.PaymentAvailability | ResponseDTOs.Get.Orders.PaymentAvailabilityResponse |
| Entities.Orders.CheckoutRequestStatus | DTOs.Orders.CheckoutRequestStatus |
| DTOs.Orders.CheckoutRequestStatus | ResponseDTOs.Get.Orders.CheckoutRequestStatusResponse |
| Entities.Orders.RefundRecord | DTOs.Orders.RefundRecord |
| DTOs.Orders.RefundRecord | ResponseDTOs.Get.Orders.RefundRecordResponse |
| Entities.Orders.ReturnPolicy | DTOs.Orders.ReturnPolicy |
| DTOs.Orders.ReturnPolicy | ResponseDTOs.Get.Orders.ReturnPolicyResponse |
| Entities.Orders.ReturnOverview | DTOs.Orders.ReturnOverview |
| DTOs.Orders.ReturnOverview | ResponseDTOs.Get.Orders.ReturnOverviewResponse |
| Entities.Orders.ReturnRecord | DTOs.Orders.ReturnRecord |
| DTOs.Orders.ReturnRecord | ResponseDTOs.Get.Orders.ReturnRecordResponse |
| Entities.Orders.ReturnEvent | DTOs.Orders.ReturnEvent |
| DTOs.Orders.ReturnEvent | ResponseDTOs.Get.Orders.ReturnEventResponse |
| Entities.Orders.ReturnOption | DTOs.Orders.ReturnOption |
| DTOs.Orders.ReturnOption | ResponseDTOs.Get.Orders.ReturnOptionResponse |
| DTOs.Orders.ReturnPolicyInput | Entities.Orders.ReturnPolicy |
| DTOs.Orders.ShipmentTrackingInput | Entities.Orders.ShipmentTrackingDetails |
| GetDTOs.Orders.SearchMyOrdersRequest | DTOs.Orders.OrderPageInput |
| PageResult&lt;Entities.Orders.OrderSummary&gt; | PageResult&lt;DTOs.Orders.OrderSummary&gt; |
| PageResult&lt;DTOs.Orders.OrderSummary&gt; | PageResult&lt;ResponseDTOs.Get.Orders.OrderSummaryResponse&gt; |
| GetDTOs.Orders.SearchOrdersRequest | DTOs.Orders.OrderPageInput |
| PageResult&lt;Entities.Orders.OrderLookupResult&gt; | PageResult&lt;DTOs.Orders.OrderLookupResult&gt; |
| PageResult&lt;DTOs.Orders.OrderLookupResult&gt; | PageResult&lt;ResponseDTOs.Get.Orders.OrderLookupResultResponse&gt; |
| GetDTOs.Orders.GetDirectOffersRequest | DTOs.Orders.DirectPurchaseInput |
| PostDTOs.Orders.CreateDisputeRequest | DTOs.Orders.DisputeInput |
| PutDTOs.Orders.ResolveDisputeRequest | DTOs.Orders.DisputeResolutionInput |
| PostDTOs.Orders.ConfirmRevisionBalanceRequest | DTOs.Orders.RevisionBalanceInput |
| PostDTOs.Orders.ConfirmCashPaymentRequest | DTOs.Orders.CashPaymentConfirmationInput |
| PostDTOs.Orders.VerifyRazorpayPaymentRequest | DTOs.Orders.RazorpayVerificationInput |
| PostDTOs.Orders.CheckoutRequest | DTOs.Orders.CheckoutInput |
| PostDTOs.Orders.CheckoutShopRequest | DTOs.Orders.ShopCheckoutSelectionInput |
| PostDTOs.Orders.CheckoutSubstitutionPreferenceRequest | DTOs.Orders.CheckoutItemSubstitutionPreferenceInput |
| PostDTOs.Orders.PreviewCheckoutRequest | DTOs.Orders.CheckoutInput |
| PostDTOs.Orders.PreviewCheckoutShopRequest | DTOs.Orders.ShopCheckoutSelectionInput |
| PostDTOs.Orders.PreviewSubstitutionPreferenceRequest | DTOs.Orders.CheckoutItemSubstitutionPreferenceInput |
| GetDTOs.Orders.GetDirectItemRequest | DTOs.Orders.DirectPurchaseInput |
| PostDTOs.Orders.PreviewDirectCheckoutRequest | DTOs.Orders.DirectCheckoutInput |
| PostDTOs.Orders.PreviewDirectCheckoutShopRequest | DTOs.Orders.ShopCheckoutSelectionInput |
| PostDTOs.Orders.PreviewDirectSubstitutionPreferenceRequest | DTOs.Orders.CheckoutItemSubstitutionPreferenceInput |
| PostDTOs.Orders.PreviewDirectCheckoutItemRequest | DTOs.Orders.DirectPurchaseInput |
| PostDTOs.Orders.DirectCheckoutRequest | DTOs.Orders.DirectCheckoutInput |
| PostDTOs.Orders.DirectCheckoutShopRequest | DTOs.Orders.ShopCheckoutSelectionInput |
| PostDTOs.Orders.DirectCheckoutSubstitutionPreferenceRequest | DTOs.Orders.CheckoutItemSubstitutionPreferenceInput |
| PostDTOs.Orders.DirectCheckoutItemRequest | DTOs.Orders.DirectPurchaseInput |
| PostDTOs.Orders.CreateRefundRequest | DTOs.Orders.RefundInput |
| PutDTOs.Orders.SettleRefundRequest | DTOs.Orders.RefundSettlementInput |
| PutDTOs.Orders.SaveReturnPolicyRequest | DTOs.Orders.ReturnPolicyInput |
| PostDTOs.Orders.CreateReturnRequest | DTOs.Orders.ReturnCreateInput |
| PutDTOs.Orders.UpdateReturnRequest | DTOs.Orders.ReturnUpdateInput |
| PutDTOs.Orders.SetShipmentTrackingRequest | DTOs.Orders.ShipmentTrackingInput |
| PutDTOs.Orders.UpdateOrderStatusRequest | DTOs.Orders.OrderStatusInput |
| Entities.Orders.SubstitutionProposal | DTOs.Orders.SubstitutionProposal |
| DTOs.Orders.SubstitutionProposal | ResponseDTOs.Get.Orders.SubstitutionProposalResponse |
| PostDTOs.Orders.ProposeSubstitutionRequest | DTOs.Orders.SubstitutionProposalInput |
| PutDTOs.Orders.DecideSubstitutionRequest | DTOs.Orders.SubstitutionDecisionInput |
| PostDTOs.Orders.ReturnsRefundRequest | DTOs.Orders.ReturnsRefundInput |
| PostDTOs.Orders.PaymentRecoveryResumeRequest | DTOs.Orders.PaymentRecoveryResumeInput |
| PostDTOs.Orders.OrderReorderRequest | DTOs.Orders.OrderReorderInput |
| PostDTOs.Orders.CancelOrderRequest | DTOs.Orders.CancelOrderInput |

## Reports

| Source | Destination |
| --- | --- |
| Entities.Reports.SalesSummary | DTOs.Reports.SalesSummary |
| DTOs.Reports.SalesSummary | ResponseDTOs.Get.Reports.SalesSummaryResponse |
| Entities.Reports.OperationsReport | DTOs.Reports.OperationsReport |
| DTOs.Reports.OperationsReport | ResponseDTOs.Get.Reports.OperationsReportResponse |
| Entities.Reports.OperationalMetrics | DTOs.Reports.OperationalMetrics |
| DTOs.Reports.OperationalMetrics | ResponseDTOs.Get.Reports.OperationalMetricsResponse |
| Entities.Reports.OperationalMoney | DTOs.Reports.OperationalMoney |
| DTOs.Reports.OperationalMoney | ResponseDTOs.Get.Reports.OperationalMoneyResponse |
| Entities.Reports.SlotUtilization | DTOs.Reports.SlotUtilization |
| DTOs.Reports.SlotUtilization | ResponseDTOs.Get.Reports.SlotUtilizationResponse |
| Entities.Reports.PopularProductReportItem | DTOs.Reports.PopularProductReportItem |
| DTOs.Reports.PopularProductReportItem | ResponseDTOs.Get.Reports.PopularProductReportItemResponse |

## Reviews

| Source | Destination |
| --- | --- |
| Entities.Reviews.ProductReviewReport | DTOs.Reviews.ProductReviewReport |
| DTOs.Reviews.ProductReviewReport | ResponseDTOs.Get.Reviews.ProductReviewReportResponse |
| Entities.Reviews.ProductReview | DTOs.Reviews.ProductReview |
| DTOs.Reviews.ProductReview | ResponseDTOs.Get.Reviews.ProductReviewResponse |
| PutDTOs.Reviews.ResolveReviewReportRequest | DTOs.Reviews.ReviewReportResolutionInput |
| PutDTOs.Reviews.SubmitReviewRequest | DTOs.Reviews.ProductReviewInput |
| PostDTOs.Reviews.ReportReviewRequest | DTOs.Reviews.ReviewReportInput |
| DeleteDTOs.Reviews.DeleteReviewsMineRequest | DTOs.Reviews.DeleteReviewsMineInput |

## Shopping

| Source | Destination |
| --- | --- |
| Entities.Shopping.LoyaltyLedger | DTOs.Shopping.LoyaltyEntry |
| DTOs.Shopping.LoyaltyEntry | ResponseDTOs.Get.Shopping.LoyaltyEntryResponse |
| Entities.Shopping.Address | DTOs.Shopping.Address |
| DTOs.Shopping.Address | ResponseDTOs.Get.Shopping.AddressResponse |
| Entities.Shopping.Cart | DTOs.Shopping.Cart |
| DTOs.Shopping.Cart | ResponseDTOs.Get.Shopping.CartResponse |
| Entities.Shopping.CartItem | DTOs.Shopping.CartItem |
| DTOs.Shopping.CartItem | ResponseDTOs.Get.Shopping.CartItemResponse |
| Entities.Shopping.CouponOffer | DTOs.Shopping.CouponOffer |
| DTOs.Shopping.CouponOffer | ResponseDTOs.Get.Shopping.CouponOfferResponse |
| Entities.Shopping.Coupon | DTOs.Shopping.Coupon |
| DTOs.Shopping.Coupon | ResponseDTOs.Get.Shopping.CouponResponse |
| DTOs.Shopping.LoyaltyWallet | ResponseDTOs.Get.Shopping.LoyaltyWalletResponse |
| Entities.Shopping.LoyaltyShopSettings | DTOs.Shopping.LoyaltyShopSettings |
| DTOs.Shopping.LoyaltyShopSettings | ResponseDTOs.Get.Shopping.LoyaltyShopSettingsResponse |
| Entities.Shopping.ProductAlert | DTOs.Shopping.ProductAlert |
| DTOs.Shopping.ProductAlert | ResponseDTOs.Get.Shopping.ProductAlertResponse |
| Entities.Shopping.ShoppingPreference | DTOs.Shopping.ShoppingPreference |
| DTOs.Shopping.ShoppingPreference | ResponseDTOs.Get.Shopping.ShoppingPreferenceResponse |
| Entities.Shopping.Wishlist | DTOs.Shopping.Wishlist |
| DTOs.Shopping.Wishlist | ResponseDTOs.Get.Shopping.WishlistResponse |
| Entities.Shopping.WishlistItem | DTOs.Shopping.WishlistItem |
| DTOs.Shopping.WishlistItem | ResponseDTOs.Get.Shopping.WishlistItemResponse |
| DTOs.Shopping.ShoppingPreferenceInput | Entities.Shopping.ShoppingPreference |
| PostDTOs.Shopping.CreateAddressRequest | DTOs.Shopping.AddressInput |
| PutDTOs.Shopping.UpdateAddressRequest | DTOs.Shopping.AddressInput |
| PostDTOs.Shopping.AddCartItemRequest | DTOs.Shopping.CartItemInput |
| PutDTOs.Shopping.UpdateCartItemRequest | DTOs.Shopping.CartItemInput |
| PostDTOs.Shopping.CreateCouponRequest | DTOs.Shopping.CouponInput |
| PutDTOs.Shopping.UpdateCouponRequest | DTOs.Shopping.CouponInput |
| PutDTOs.Shopping.SetShopLoyaltyParticipationRequest | DTOs.Shopping.LoyaltyParticipationInput |
| PutDTOs.Shopping.SetProductAlertRequest | DTOs.Shopping.ProductAlertInput |
| PutDTOs.Shopping.SetShoppingPreferenceRequest | DTOs.Shopping.ShoppingPreferenceInput |
| PutDTOs.Shopping.SetWishlistReminderRequest | DTOs.Shopping.WishlistReminderInput |
| PostDTOs.Shopping.CompleteWishlistReminderRequest | DTOs.Shopping.WishlistReminderInput |
| PostDTOs.Shopping.CreateWishlistRequest | DTOs.Shopping.WishlistInput |
| PutDTOs.Shopping.UpdateWishlistRequest | DTOs.Shopping.WishlistInput |
| PutDTOs.Shopping.UpdateWishlistItemQuantityRequest | DTOs.Shopping.WishlistItemInput |
| DTOs.Shopping.CouponInput | Entities.Shopping.Coupon |
| PutDTOs.Shopping.SetDefaultAddressRequest | DTOs.Shopping.SetDefaultAddressInput |
| DeleteDTOs.Shopping.DeleteAddressRequest | DTOs.Shopping.DeleteAddressInput |
| DeleteDTOs.Shopping.DeleteWishlistRequest | DTOs.Shopping.DeleteWishlistInput |
| PostDTOs.Shopping.WishlistAddItemRequest | DTOs.Shopping.WishlistAddItemInput |
| DeleteDTOs.Shopping.WishlistRemoveItemRequest | DTOs.Shopping.WishlistRemoveItemInput |
| DeleteDTOs.Shopping.DeleteProductAlertRequest | DTOs.Shopping.DeleteProductAlertInput |
| DeleteDTOs.Shopping.DeleteCouponsRequest | DTOs.Shopping.DeleteCouponsInput |
| DeleteDTOs.Shopping.CartRemoveItemRequest | DTOs.Shopping.CartRemoveItemInput |

## Support

| Source | Destination |
| --- | --- |
| Entities.Support.SupportCaseDetail | DTOs.Support.SupportCaseDetail |
| DTOs.Support.SupportCaseDetail | ResponseDTOs.Get.Support.SupportCaseDetailResponse |
| Entities.Support.SupportCase | DTOs.Support.SupportCase |
| DTOs.Support.SupportCase | ResponseDTOs.Get.Support.SupportCaseResponse |
| Entities.Support.SupportMessage | DTOs.Support.SupportMessage |
| DTOs.Support.SupportMessage | ResponseDTOs.Get.Support.SupportMessageResponse |
| Entities.Support.SupportAttachment | DTOs.Support.SupportAttachment |
| DTOs.Support.SupportAttachment | ResponseDTOs.Get.Support.SupportAttachmentResponse |
| PutDTOs.Support.ResolveQualityIssueRequest | DTOs.Support.QualityResolutionInput |
| PostDTOs.Support.CreateSupportRequest | DTOs.Support.SupportCreateInput |
| PostDTOs.Support.ReplySupportRequest | DTOs.Support.SupportMessageInput |
| PutDTOs.Support.SetSupportStatusRequest | DTOs.Support.SupportStatusInput |

## Tax

| Source | Destination |
| --- | --- |
| Entities.Tax.BranchTaxSettings | DTOs.Tax.BranchTaxSettings |
| DTOs.Tax.BranchTaxSettings | ResponseDTOs.Get.Tax.BranchTaxSettingsResponse |
| Entities.Tax.CheckoutTaxSummary | DTOs.Tax.CheckoutTaxSummary |
| DTOs.Tax.CheckoutTaxSummary | ResponseDTOs.Get.Tax.CheckoutTaxSummaryResponse |
| Entities.Tax.ShipmentTaxSummary | DTOs.Tax.ShipmentTaxSummary |
| DTOs.Tax.ShipmentTaxSummary | ResponseDTOs.Get.Tax.ShipmentTaxSummaryResponse |
| Entities.Tax.OrderTaxLine | DTOs.Tax.OrderTaxLine |
| DTOs.Tax.OrderTaxLine | ResponseDTOs.Get.Tax.OrderTaxLineResponse |
| Entities.Tax.TaxAmounts | DTOs.Tax.TaxAmounts |
| DTOs.Tax.TaxAmounts | ResponseDTOs.Get.Tax.TaxAmountsResponse |
| Entities.Tax.ProductTaxSettings | DTOs.Tax.ProductTaxSettings |
| DTOs.Tax.ProductTaxSettings | ResponseDTOs.Get.Tax.ProductTaxSettingsResponse |
| DTOs.Tax.BranchTaxInput | Entities.Tax.BranchTaxConfiguration |
| DTOs.Tax.ProductTaxInput | Entities.Tax.ProductTaxConfiguration |
| PutDTOs.Tax.SetBranchTaxRequest | DTOs.Tax.BranchTaxInput |
| PutDTOs.Tax.SetProductTaxRequest | DTOs.Tax.ProductTaxInput |

## Validation

| Source | Destination |
| --- | --- |
| GetDTOs.Validation.SearchRequest | DTOs.Validation.LookupInput |
| GetDTOs.Validation.SearchCandidatesRequest | DTOs.Validation.LookupInput |

Nullable collection handling: ProfileMapper uses AllowNullCollections = true so omitted cart selections remain null and explicitly empty selections remain empty. Both cases require separate validation.
