# Domain mapping coverage

Migrated 99 entity/read-model declarations, 64 input DTO shapes, 77 DTO/response pairs and 91 operation-specific HTTP request classes across 168 controller actions.

All mapping configuration is in ProfileMapper. Services retain domain calculations, ownership checks and transaction handling. HTTP request conversion and DTO/response projection are explicit presentation-boundary mappings; repository rows are not serialized directly. Compatibility aliases keep internal business code source-compatible while resolving to separated entity/input DTO classes.

## Auditing

- AuditLogEntry → global::FreshCart.Common.Dto.Auditing.AuditLogEntryDto
- global::FreshCart.Common.Dto.Auditing.AuditLogEntryDto → global::FreshCart.Common.Responses.Get.Auditing.AuditLogEntryResponse

## Auth

- EmailVerificationStatus → global::FreshCart.Common.Dto.Auth.EmailVerificationStatusDto
- global::FreshCart.Common.Dto.Auth.EmailVerificationStatusDto → global::FreshCart.Common.Responses.Get.Auth.EmailVerificationStatusResponse
- VerificationSendResult → global::FreshCart.Common.Dto.Auth.VerificationSendResultDto
- global::FreshCart.Common.Dto.Auth.VerificationSendResultDto → global::FreshCart.Common.Responses.Get.Auth.VerificationSendResultResponse
- VerificationResult → global::FreshCart.Common.Dto.Auth.VerificationResultDto
- global::FreshCart.Common.Dto.Auth.VerificationResultDto → global::FreshCart.Common.Responses.Get.Auth.VerificationResultResponse
- AccountSession → global::FreshCart.Common.Dto.Auth.AccountSessionDto
- global::FreshCart.Common.Dto.Auth.AccountSessionDto → global::FreshCart.Common.Responses.Get.Auth.AccountSessionResponse
- SessionRevocationResult → global::FreshCart.Common.Dto.Auth.SessionRevocationResultDto
- global::FreshCart.Common.Dto.Auth.SessionRevocationResultDto → global::FreshCart.Common.Responses.Get.Auth.SessionRevocationResultResponse
- global::FreshCart.Common.Requests.Put.Auth.UpdateProfileUserProfileRequest → global::FreshCart.Common.Dto.Auth.UserProfileInputDto
- global::FreshCart.Common.Requests.Post.Auth.VerifyEmailVerifyEmailRequest → global::FreshCart.Common.Dto.Auth.VerifyEmailInputDto
- global::FreshCart.Common.Requests.Post.Auth.ForgotPasswordForgotPasswordRequest → global::FreshCart.Common.Dto.Auth.ForgotPasswordInputDto
- global::FreshCart.Common.Requests.Post.Auth.ResetPasswordResetPasswordRequest → global::FreshCart.Common.Dto.Auth.ResetPasswordInputDto
- global::FreshCart.Common.Requests.Post.Auth.ChangePasswordChangePasswordRequest → global::FreshCart.Common.Dto.Auth.ChangePasswordInputDto
- global::FreshCart.Common.Requests.Post.Auth.RegisterRegisterRequest → global::FreshCart.Common.Dto.Auth.RegisterInputDto
- global::FreshCart.Common.Requests.Post.Auth.LoginLoginRequest → global::FreshCart.Common.Dto.Auth.LoginInputDto
- global::FreshCart.Common.Requests.Post.Auth.RefreshRefreshTokenRequest → global::FreshCart.Common.Dto.Auth.RefreshTokenInputDto
- global::FreshCart.Common.Requests.Post.Auth.CreateCreateSuperUserRequest → global::FreshCart.Common.Dto.Auth.CreateSuperUserInputDto
- global::FreshCart.Common.Requests.Post.Auth.BootstrapCreateSuperUserRequest → global::FreshCart.Common.Dto.Auth.CreateSuperUserInputDto
- global::FreshCart.Common.Requests.Post.Auth.CreateCreateManagedUserRequest → global::FreshCart.Common.Dto.Auth.CreateManagedUserInputDto
- global::FreshCart.Common.Requests.Put.Auth.UpdateUpdateManagedUserRequest → global::FreshCart.Common.Dto.Auth.UpdateManagedUserInputDto

## Catalog

- Product → global::FreshCart.Common.Dto.Catalog.ProductDto
- global::FreshCart.Common.Dto.Catalog.ProductDto → global::FreshCart.Common.Responses.Get.Catalog.ProductResponse
- Category → global::FreshCart.Common.Dto.Catalog.CategoryDto
- global::FreshCart.Common.Dto.Catalog.CategoryDto → global::FreshCart.Common.Responses.Get.Catalog.CategoryResponse
- ProductImage → global::FreshCart.Common.Dto.Catalog.ProductImageDto
- global::FreshCart.Common.Dto.Catalog.ProductImageDto → global::FreshCart.Common.Responses.Get.Catalog.ProductImageResponse
- ProductVariant → global::FreshCart.Common.Dto.Catalog.ProductVariantDto
- global::FreshCart.Common.Dto.Catalog.ProductVariantDto → global::FreshCart.Common.Responses.Get.Catalog.ProductVariantResponse
- global::FreshCart.Common.Requests.Get.Catalog.ProductsProductPageRequest → global::FreshCart.Common.Dto.Catalog.ProductPageInputDto
- global::FreshCart.Common.Requests.Post.Catalog.CreateCategoryRequest → global::FreshCart.Common.Dto.Catalog.CategoryInputDto
- global::FreshCart.Common.Requests.Put.Catalog.UpdateCategoryRequest → global::FreshCart.Common.Dto.Catalog.CategoryInputDto
- global::FreshCart.Common.Requests.Put.Catalog.SetActivationCategoryActivationRequest → global::FreshCart.Common.Dto.Catalog.CategoryActivationInputDto
- global::FreshCart.Common.Requests.Post.Catalog.CreateProductImageRequest → global::FreshCart.Common.Dto.Catalog.ProductImageInputDto
- global::FreshCart.Common.Requests.Put.Catalog.UpdateProductImageRequest → global::FreshCart.Common.Dto.Catalog.ProductImageInputDto
- global::FreshCart.Common.Requests.Post.Catalog.CreateProductCreateRequest → global::FreshCart.Common.Dto.Catalog.ProductCreateInputDto
- global::FreshCart.Common.Requests.Put.Catalog.UpdateProductUpdateRequest → global::FreshCart.Common.Dto.Catalog.ProductUpdateInputDto
- global::FreshCart.Common.Requests.Post.Catalog.CreateProductVariantRequest → global::FreshCart.Common.Dto.Catalog.ProductVariantInputDto
- global::FreshCart.Common.Requests.Put.Catalog.UpdateProductVariantRequest → global::FreshCart.Common.Dto.Catalog.ProductVariantInputDto

## Inventory

- InventoryItem → global::FreshCart.Common.Dto.Inventory.InventoryItemDto
- global::FreshCart.Common.Dto.Inventory.InventoryItemDto → global::FreshCart.Common.Responses.Get.Inventory.InventoryItemResponse
- global::FreshCart.Common.Requests.Put.Inventory.SetReorderLevelReorderLevelRequest → global::FreshCart.Common.Dto.Inventory.ReorderLevelInputDto
- global::FreshCart.Common.Requests.Post.Inventory.AdjustInventoryAdjustmentRequest → global::FreshCart.Common.Dto.Inventory.InventoryAdjustmentInputDto

## Marketplace

- ShopMemberCandidate → global::FreshCart.Common.Dto.Marketplace.ShopMemberCandidateDto
- global::FreshCart.Common.Dto.Marketplace.ShopMemberCandidateDto → global::FreshCart.Common.Responses.Get.Marketplace.ShopMemberCandidateResponse
- DeliveryZone → global::FreshCart.Common.Dto.Marketplace.DeliveryZoneDto
- global::FreshCart.Common.Dto.Marketplace.DeliveryZoneDto → global::FreshCart.Common.Responses.Get.Marketplace.DeliveryZoneResponse
- DeliverySlot → global::FreshCart.Common.Dto.Marketplace.DeliverySlotDto
- global::FreshCart.Common.Dto.Marketplace.DeliverySlotDto → global::FreshCart.Common.Responses.Get.Marketplace.DeliverySlotResponse
- DeliverySlotAvailability → global::FreshCart.Common.Dto.Marketplace.DeliverySlotAvailabilityDto
- global::FreshCart.Common.Dto.Marketplace.DeliverySlotAvailabilityDto → global::FreshCart.Common.Responses.Get.Marketplace.DeliverySlotAvailabilityResponse
- ShopBranch → global::FreshCart.Common.Dto.Marketplace.ShopBranchDto
- global::FreshCart.Common.Dto.Marketplace.ShopBranchDto → global::FreshCart.Common.Responses.Get.Marketplace.ShopBranchResponse
- ShopMembership → global::FreshCart.Common.Dto.Marketplace.ShopMembershipDto
- global::FreshCart.Common.Dto.Marketplace.ShopMembershipDto → global::FreshCart.Common.Responses.Get.Marketplace.ShopMembershipResponse
- Shop → global::FreshCart.Common.Dto.Marketplace.ShopDto
- global::FreshCart.Common.Dto.Marketplace.ShopDto → global::FreshCart.Common.Responses.Get.Marketplace.ShopResponse
- global::FreshCart.Common.Requests.Post.Marketplace.CreateZoneDeliveryZoneRequest → global::FreshCart.Common.Dto.Marketplace.DeliveryZoneInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.UpdateZoneDeliveryZoneRequest → global::FreshCart.Common.Dto.Marketplace.DeliveryZoneInputDto
- global::FreshCart.Common.Requests.Post.Marketplace.CreateSlotDeliverySlotRequest → global::FreshCart.Common.Dto.Marketplace.DeliverySlotInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.UpdateSlotDeliverySlotRequest → global::FreshCart.Common.Dto.Marketplace.DeliverySlotInputDto
- global::FreshCart.Common.Requests.Post.Marketplace.CreateShopBranchRequest → global::FreshCart.Common.Dto.Marketplace.ShopBranchInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.UpdateShopBranchRequest → global::FreshCart.Common.Dto.Marketplace.ShopBranchInputDto
- global::FreshCart.Common.Requests.Post.Marketplace.AddShopMembershipRequest → global::FreshCart.Common.Dto.Marketplace.ShopMembershipInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.UpdateShopMembershipRequest → global::FreshCart.Common.Dto.Marketplace.ShopMembershipInputDto
- global::FreshCart.Common.Requests.Post.Marketplace.CreateShopRequest → global::FreshCart.Common.Dto.Marketplace.ShopInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.UpdateShopRequest → global::FreshCart.Common.Dto.Marketplace.ShopInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.SetStatusShopStatusRequest → global::FreshCart.Common.Dto.Marketplace.ShopStatusInputDto
- global::FreshCart.Common.Requests.Put.Marketplace.SetPlatformFeePlatformFeeRequest → global::FreshCart.Common.Dto.Marketplace.PlatformFeeInputDto

## Notifications

- UserNotification → global::FreshCart.Common.Dto.Notifications.UserNotificationDto
- global::FreshCart.Common.Dto.Notifications.UserNotificationDto → global::FreshCart.Common.Responses.Get.Notifications.UserNotificationResponse
- OrderEmail → global::FreshCart.Common.Dto.Notifications.OrderEmailDto
- global::FreshCart.Common.Dto.Notifications.OrderEmailDto → global::FreshCart.Common.Responses.Get.Notifications.OrderEmailResponse

## Operations

- ReadinessReport → global::FreshCart.Common.Dto.Operations.ReadinessReportDto
- global::FreshCart.Common.Dto.Operations.ReadinessReportDto → global::FreshCart.Common.Responses.Get.Operations.ReadinessReportResponse
- ReadinessCheck → global::FreshCart.Common.Dto.Operations.ReadinessCheckDto
- global::FreshCart.Common.Dto.Operations.ReadinessCheckDto → global::FreshCart.Common.Responses.Get.Operations.ReadinessCheckResponse
- HealthStatus → global::FreshCart.Common.Dto.Operations.HealthStatusDto
- global::FreshCart.Common.Dto.Operations.HealthStatusDto → global::FreshCart.Common.Responses.Get.Operations.HealthStatusResponse

## Orders

- OrderSummary → global::FreshCart.Common.Dto.Orders.OrderSummaryDto
- global::FreshCart.Common.Dto.Orders.OrderSummaryDto → global::FreshCart.Common.Responses.Get.Orders.OrderSummaryResponse
- OrderLookupResult → global::FreshCart.Common.Dto.Orders.OrderLookupResultDto
- global::FreshCart.Common.Dto.Orders.OrderLookupResultDto → global::FreshCart.Common.Responses.Get.Orders.OrderLookupResultResponse
- OrderDispute → global::FreshCart.Common.Dto.Orders.OrderDisputeDto
- global::FreshCart.Common.Dto.Orders.OrderDisputeDto → global::FreshCart.Common.Responses.Get.Orders.OrderDisputeResponse
- OrderDocument → global::FreshCart.Common.Dto.Orders.OrderDocumentDto
- global::FreshCart.Common.Dto.Orders.OrderDocumentDto → global::FreshCart.Common.Responses.Get.Orders.OrderDocumentResponse
- OrderShipmentDocument → global::FreshCart.Common.Dto.Orders.OrderShipmentDocumentDto
- global::FreshCart.Common.Dto.Orders.OrderShipmentDocumentDto → global::FreshCart.Common.Responses.Get.Orders.OrderShipmentDocumentResponse
- ShipmentTracking → global::FreshCart.Common.Dto.Orders.ShipmentTrackingDto
- global::FreshCart.Common.Dto.Orders.ShipmentTrackingDto → global::FreshCart.Common.Responses.Get.Orders.ShipmentTrackingResponse
- ShipmentTrackingRequest → global::FreshCart.Common.Dto.Orders.ShipmentTrackingRequestDto
- global::FreshCart.Common.Dto.Orders.ShipmentTrackingRequestDto → global::FreshCart.Common.Responses.Get.Orders.ShipmentTrackingRequestResponse
- OrderItemSummary → global::FreshCart.Common.Dto.Orders.OrderItemSummaryDto
- global::FreshCart.Common.Dto.Orders.OrderItemSummaryDto → global::FreshCart.Common.Responses.Get.Orders.OrderItemSummaryResponse
- PaymentRecord → global::FreshCart.Common.Dto.Orders.PaymentRecordDto
- global::FreshCart.Common.Dto.Orders.PaymentRecordDto → global::FreshCart.Common.Responses.Get.Orders.PaymentRecordResponse
- OrderTimelineEntry → global::FreshCart.Common.Dto.Orders.OrderTimelineEntryDto
- global::FreshCart.Common.Dto.Orders.OrderTimelineEntryDto → global::FreshCart.Common.Responses.Get.Orders.OrderTimelineEntryResponse
- OrderDetail → global::FreshCart.Common.Dto.Orders.OrderDetailDto
- global::FreshCart.Common.Dto.Orders.OrderDetailDto → global::FreshCart.Common.Responses.Get.Orders.OrderDetailResponse
- ShopOrderDetail → global::FreshCart.Common.Dto.Orders.ShopOrderDetailDto
- global::FreshCart.Common.Dto.Orders.ShopOrderDetailDto → global::FreshCart.Common.Responses.Get.Orders.ShopOrderDetailResponse
- ShopOrderSummary → global::FreshCart.Common.Dto.Orders.ShopOrderSummaryDto
- global::FreshCart.Common.Dto.Orders.ShopOrderSummaryDto → global::FreshCart.Common.Responses.Get.Orders.ShopOrderSummaryResponse
- ReorderResult → global::FreshCart.Common.Dto.Orders.ReorderResultDto
- global::FreshCart.Common.Dto.Orders.ReorderResultDto → global::FreshCart.Common.Responses.Get.Orders.ReorderResultResponse
- CheckoutQuote → global::FreshCart.Common.Dto.Orders.CheckoutQuoteDto
- global::FreshCart.Common.Dto.Orders.CheckoutQuoteDto → global::FreshCart.Common.Responses.Get.Orders.CheckoutQuoteResponse
- PaymentAvailability → global::FreshCart.Common.Dto.Orders.PaymentAvailabilityDto
- global::FreshCart.Common.Dto.Orders.PaymentAvailabilityDto → global::FreshCart.Common.Responses.Get.Orders.PaymentAvailabilityResponse
- CheckoutRequestStatus → global::FreshCart.Common.Dto.Orders.CheckoutRequestStatusDto
- global::FreshCart.Common.Dto.Orders.CheckoutRequestStatusDto → global::FreshCart.Common.Responses.Get.Orders.CheckoutRequestStatusResponse
- RefundRecord → global::FreshCart.Common.Dto.Orders.RefundRecordDto
- global::FreshCart.Common.Dto.Orders.RefundRecordDto → global::FreshCart.Common.Responses.Get.Orders.RefundRecordResponse
- ReturnPolicy → global::FreshCart.Common.Dto.Orders.ReturnPolicyDto
- global::FreshCart.Common.Dto.Orders.ReturnPolicyDto → global::FreshCart.Common.Responses.Get.Orders.ReturnPolicyResponse
- ReturnOverview → global::FreshCart.Common.Dto.Orders.ReturnOverviewDto
- global::FreshCart.Common.Dto.Orders.ReturnOverviewDto → global::FreshCart.Common.Responses.Get.Orders.ReturnOverviewResponse
- ReturnRecord → global::FreshCart.Common.Dto.Orders.ReturnRecordDto
- global::FreshCart.Common.Dto.Orders.ReturnRecordDto → global::FreshCart.Common.Responses.Get.Orders.ReturnRecordResponse
- ReturnEvent → global::FreshCart.Common.Dto.Orders.ReturnEventDto
- global::FreshCart.Common.Dto.Orders.ReturnEventDto → global::FreshCart.Common.Responses.Get.Orders.ReturnEventResponse
- ReturnOption → global::FreshCart.Common.Dto.Orders.ReturnOptionDto
- global::FreshCart.Common.Dto.Orders.ReturnOptionDto → global::FreshCart.Common.Responses.Get.Orders.ReturnOptionResponse
- global::FreshCart.Common.Dto.Orders.ReturnPolicyInputDto → ReturnPolicy
- global::FreshCart.Common.Dto.Orders.ShipmentTrackingInputDto → ShipmentTrackingRequest
- global::FreshCart.Common.Requests.Get.Orders.MineOrderPageRequest → global::FreshCart.Common.Dto.Orders.OrderPageInputDto
- global::FreshCart.Common.Requests.Get.Orders.OrdersOrderPageRequest → global::FreshCart.Common.Dto.Orders.OrderPageInputDto
- global::FreshCart.Common.Requests.Get.Orders.GetDirectOffersDirectPurchaseRequest → global::FreshCart.Common.Dto.Orders.DirectPurchaseInputDto
- global::FreshCart.Common.Requests.Post.Orders.CreateDisputeRequest → global::FreshCart.Common.Dto.Orders.DisputeInputDto
- global::FreshCart.Common.Requests.Put.Orders.ResolveDisputeResolutionRequest → global::FreshCart.Common.Dto.Orders.DisputeResolutionInputDto
- global::FreshCart.Common.Requests.Post.Orders.ConfirmRevisionBalanceRequest → global::FreshCart.Common.Dto.Orders.RevisionBalanceInputDto
- global::FreshCart.Common.Requests.Post.Orders.ConfirmCashPaymentCashPaymentConfirmationRequest → global::FreshCart.Common.Dto.Orders.CashPaymentConfirmationInputDto
- global::FreshCart.Common.Requests.Post.Orders.VerifyRazorpayPaymentRazorpayVerificationRequest → global::FreshCart.Common.Dto.Orders.RazorpayVerificationInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutCheckoutRequest → global::FreshCart.Common.Dto.Orders.CheckoutInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutCheckoutShopCheckoutSelectionRequest → global::FreshCart.Common.Dto.Orders.ShopCheckoutSelectionInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutCheckoutCheckoutItemSubstitutionPreferenceRequest → global::FreshCart.Common.Dto.Orders.CheckoutItemSubstitutionPreferenceInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewCheckoutRequest → global::FreshCart.Common.Dto.Orders.CheckoutInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewCheckoutShopCheckoutSelectionRequest → global::FreshCart.Common.Dto.Orders.ShopCheckoutSelectionInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewCheckoutCheckoutItemSubstitutionPreferenceRequest → global::FreshCart.Common.Dto.Orders.CheckoutItemSubstitutionPreferenceInputDto
- global::FreshCart.Common.Requests.Get.Orders.GetDirectItemDirectPurchaseRequest → global::FreshCart.Common.Dto.Orders.DirectPurchaseInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewDirectDirectCheckoutRequest → global::FreshCart.Common.Dto.Orders.DirectCheckoutInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewDirectDirectCheckoutShopCheckoutSelectionRequest → global::FreshCart.Common.Dto.Orders.ShopCheckoutSelectionInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewDirectDirectCheckoutCheckoutItemSubstitutionPreferenceRequest → global::FreshCart.Common.Dto.Orders.CheckoutItemSubstitutionPreferenceInputDto
- global::FreshCart.Common.Requests.Post.Orders.PreviewDirectDirectCheckoutDirectPurchaseRequest → global::FreshCart.Common.Dto.Orders.DirectPurchaseInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutDirectDirectCheckoutRequest → global::FreshCart.Common.Dto.Orders.DirectCheckoutInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutDirectDirectCheckoutShopCheckoutSelectionRequest → global::FreshCart.Common.Dto.Orders.ShopCheckoutSelectionInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutDirectDirectCheckoutCheckoutItemSubstitutionPreferenceRequest → global::FreshCart.Common.Dto.Orders.CheckoutItemSubstitutionPreferenceInputDto
- global::FreshCart.Common.Requests.Post.Orders.CheckoutDirectDirectCheckoutDirectPurchaseRequest → global::FreshCart.Common.Dto.Orders.DirectPurchaseInputDto
- global::FreshCart.Common.Requests.Post.Orders.CreateRequestRefundRequest → global::FreshCart.Common.Dto.Orders.RefundInputDto
- global::FreshCart.Common.Requests.Put.Orders.SettleRefundSettlementRequest → global::FreshCart.Common.Dto.Orders.RefundSettlementInputDto
- global::FreshCart.Common.Requests.Put.Orders.SavePolicyReturnPolicyRequest → global::FreshCart.Common.Dto.Orders.ReturnPolicyInputDto
- global::FreshCart.Common.Requests.Post.Orders.CreateRequestReturnCreateRequest → global::FreshCart.Common.Dto.Orders.ReturnCreateInputDto
- global::FreshCart.Common.Requests.Put.Orders.UpdateReturnUpdateRequest → global::FreshCart.Common.Dto.Orders.ReturnUpdateInputDto
- global::FreshCart.Common.Requests.Put.Orders.SetShipmentTrackingRequest → global::FreshCart.Common.Dto.Orders.ShipmentTrackingInputDto
- global::FreshCart.Common.Requests.Put.Orders.UpdateStatusOrderStatusRequest → global::FreshCart.Common.Dto.Orders.OrderStatusInputDto

## Paging

- PageResult<Product> → PageResult<global::FreshCart.Common.Dto.Catalog.ProductDto>
- PageResult<global::FreshCart.Common.Dto.Catalog.ProductDto> → PageResult<global::FreshCart.Common.Responses.Get.Catalog.ProductResponse>
- PageResult<OrderSummary> → PageResult<global::FreshCart.Common.Dto.Orders.OrderSummaryDto>
- PageResult<global::FreshCart.Common.Dto.Orders.OrderSummaryDto> → PageResult<global::FreshCart.Common.Responses.Get.Orders.OrderSummaryResponse>
- PageResult<OrderLookupResult> → PageResult<global::FreshCart.Common.Dto.Orders.OrderLookupResultDto>
- PageResult<global::FreshCart.Common.Dto.Orders.OrderLookupResultDto> → PageResult<global::FreshCart.Common.Responses.Get.Orders.OrderLookupResultResponse>
- PageResult<ShopMemberCandidate> → PageResult<global::FreshCart.Common.Dto.Marketplace.ShopMemberCandidateDto>
- PageResult<global::FreshCart.Common.Dto.Marketplace.ShopMemberCandidateDto> → PageResult<global::FreshCart.Common.Responses.Get.Marketplace.ShopMemberCandidateResponse>

## Reports

- SalesSummary → global::FreshCart.Common.Dto.Reports.SalesSummaryDto
- global::FreshCart.Common.Dto.Reports.SalesSummaryDto → global::FreshCart.Common.Responses.Get.Reports.SalesSummaryResponse
- OperationsReport → global::FreshCart.Common.Dto.Reports.OperationsReportDto
- global::FreshCart.Common.Dto.Reports.OperationsReportDto → global::FreshCart.Common.Responses.Get.Reports.OperationsReportResponse
- OperationalMetrics → global::FreshCart.Common.Dto.Reports.OperationalMetricsDto
- global::FreshCart.Common.Dto.Reports.OperationalMetricsDto → global::FreshCart.Common.Responses.Get.Reports.OperationalMetricsResponse
- OperationalMoney → global::FreshCart.Common.Dto.Reports.OperationalMoneyDto
- global::FreshCart.Common.Dto.Reports.OperationalMoneyDto → global::FreshCart.Common.Responses.Get.Reports.OperationalMoneyResponse
- SlotUtilization → global::FreshCart.Common.Dto.Reports.SlotUtilizationDto
- global::FreshCart.Common.Dto.Reports.SlotUtilizationDto → global::FreshCart.Common.Responses.Get.Reports.SlotUtilizationResponse
- PopularProductReportItem → global::FreshCart.Common.Dto.Reports.PopularProductReportItemDto
- global::FreshCart.Common.Dto.Reports.PopularProductReportItemDto → global::FreshCart.Common.Responses.Get.Reports.PopularProductReportItemResponse

## Reviews

- ProductReviewReport → global::FreshCart.Common.Dto.Reviews.ProductReviewReportDto
- global::FreshCart.Common.Dto.Reviews.ProductReviewReportDto → global::FreshCart.Common.Responses.Get.Reviews.ProductReviewReportResponse
- ProductReview → global::FreshCart.Common.Dto.Reviews.ProductReviewDto
- global::FreshCart.Common.Dto.Reviews.ProductReviewDto → global::FreshCart.Common.Responses.Get.Reviews.ProductReviewResponse
- global::FreshCart.Common.Requests.Put.Reviews.ResolveReviewReportResolutionRequest → global::FreshCart.Common.Dto.Reviews.ReviewReportResolutionInputDto
- global::FreshCart.Common.Requests.Put.Reviews.SubmitProductReviewRequest → global::FreshCart.Common.Dto.Reviews.ProductReviewInputDto
- global::FreshCart.Common.Requests.Post.Reviews.ReportReviewReportRequest → global::FreshCart.Common.Dto.Reviews.ReviewReportInputDto

## Shopping

- Address → global::FreshCart.Common.Dto.Shopping.AddressDto
- global::FreshCart.Common.Dto.Shopping.AddressDto → global::FreshCart.Common.Responses.Get.Shopping.AddressResponse
- Cart → global::FreshCart.Common.Dto.Shopping.CartDto
- global::FreshCart.Common.Dto.Shopping.CartDto → global::FreshCart.Common.Responses.Get.Shopping.CartResponse
- CartItem → global::FreshCart.Common.Dto.Shopping.CartItemDto
- global::FreshCart.Common.Dto.Shopping.CartItemDto → global::FreshCart.Common.Responses.Get.Shopping.CartItemResponse
- CouponOffer → global::FreshCart.Common.Dto.Shopping.CouponOfferDto
- global::FreshCart.Common.Dto.Shopping.CouponOfferDto → global::FreshCart.Common.Responses.Get.Shopping.CouponOfferResponse
- Coupon → global::FreshCart.Common.Dto.Shopping.CouponDto
- global::FreshCart.Common.Dto.Shopping.CouponDto → global::FreshCart.Common.Responses.Get.Shopping.CouponResponse
- LoyaltyWallet → global::FreshCart.Common.Dto.Shopping.LoyaltyWalletDto
- global::FreshCart.Common.Dto.Shopping.LoyaltyWalletDto → global::FreshCart.Common.Responses.Get.Shopping.LoyaltyWalletResponse
- LoyaltyShopSettings → global::FreshCart.Common.Dto.Shopping.LoyaltyShopSettingsDto
- global::FreshCart.Common.Dto.Shopping.LoyaltyShopSettingsDto → global::FreshCart.Common.Responses.Get.Shopping.LoyaltyShopSettingsResponse
- ProductAlert → global::FreshCart.Common.Dto.Shopping.ProductAlertDto
- global::FreshCart.Common.Dto.Shopping.ProductAlertDto → global::FreshCart.Common.Responses.Get.Shopping.ProductAlertResponse
- ShoppingPreference → global::FreshCart.Common.Dto.Shopping.ShoppingPreferenceDto
- global::FreshCart.Common.Dto.Shopping.ShoppingPreferenceDto → global::FreshCart.Common.Responses.Get.Shopping.ShoppingPreferenceResponse
- Wishlist → global::FreshCart.Common.Dto.Shopping.WishlistDto
- global::FreshCart.Common.Dto.Shopping.WishlistDto → global::FreshCart.Common.Responses.Get.Shopping.WishlistResponse
- WishlistItem → global::FreshCart.Common.Dto.Shopping.WishlistItemDto
- global::FreshCart.Common.Dto.Shopping.WishlistItemDto → global::FreshCart.Common.Responses.Get.Shopping.WishlistItemResponse
- global::FreshCart.Common.Dto.Shopping.ShoppingPreferenceInputDto → ShoppingPreference
- global::FreshCart.Common.Requests.Post.Shopping.CreateAddressRequest → global::FreshCart.Common.Dto.Shopping.AddressInputDto
- global::FreshCart.Common.Requests.Put.Shopping.UpdateAddressRequest → global::FreshCart.Common.Dto.Shopping.AddressInputDto
- global::FreshCart.Common.Requests.Post.Shopping.AddItemCartItemRequest → global::FreshCart.Common.Dto.Shopping.CartItemInputDto
- global::FreshCart.Common.Requests.Put.Shopping.UpdateItemCartItemRequest → global::FreshCart.Common.Dto.Shopping.CartItemInputDto
- global::FreshCart.Common.Requests.Post.Shopping.CreateCouponRequest → global::FreshCart.Common.Dto.Shopping.CouponInputDto
- global::FreshCart.Common.Requests.Put.Shopping.UpdateCouponRequest → global::FreshCart.Common.Dto.Shopping.CouponInputDto
- global::FreshCart.Common.Requests.Put.Shopping.SetShopLoyaltyParticipationRequest → global::FreshCart.Common.Dto.Shopping.LoyaltyParticipationInputDto
- global::FreshCart.Common.Requests.Put.Shopping.SetProductAlertRequest → global::FreshCart.Common.Dto.Shopping.ProductAlertInputDto
- global::FreshCart.Common.Requests.Put.Shopping.SetShoppingPreferenceRequest → global::FreshCart.Common.Dto.Shopping.ShoppingPreferenceInputDto
- global::FreshCart.Common.Requests.Put.Shopping.SetWishlistReminderRequest → global::FreshCart.Common.Dto.Shopping.WishlistReminderInputDto
- global::FreshCart.Common.Requests.Post.Shopping.CompleteWishlistReminderRequest → global::FreshCart.Common.Dto.Shopping.WishlistReminderInputDto
- global::FreshCart.Common.Requests.Post.Shopping.CreateWishlistRequest → global::FreshCart.Common.Dto.Shopping.WishlistInputDto
- global::FreshCart.Common.Requests.Put.Shopping.UpdateWishlistRequest → global::FreshCart.Common.Dto.Shopping.WishlistInputDto
- global::FreshCart.Common.Requests.Put.Shopping.UpdateItemQuantityWishlistItemRequest → global::FreshCart.Common.Dto.Shopping.WishlistItemInputDto

## Support

- SupportCaseDetail → global::FreshCart.Common.Dto.Support.SupportCaseDetailDto
- global::FreshCart.Common.Dto.Support.SupportCaseDetailDto → global::FreshCart.Common.Responses.Get.Support.SupportCaseDetailResponse
- SupportCase → global::FreshCart.Common.Dto.Support.SupportCaseDto
- global::FreshCart.Common.Dto.Support.SupportCaseDto → global::FreshCart.Common.Responses.Get.Support.SupportCaseResponse
- SupportMessage → global::FreshCart.Common.Dto.Support.SupportMessageDto
- global::FreshCart.Common.Dto.Support.SupportMessageDto → global::FreshCart.Common.Responses.Get.Support.SupportMessageResponse
- SupportAttachment → global::FreshCart.Common.Dto.Support.SupportAttachmentDto
- global::FreshCart.Common.Dto.Support.SupportAttachmentDto → global::FreshCart.Common.Responses.Get.Support.SupportAttachmentResponse
- global::FreshCart.Common.Requests.Put.Support.ResolveQualityResolutionRequest → global::FreshCart.Common.Dto.Support.QualityResolutionInputDto
- global::FreshCart.Common.Requests.Post.Support.CreateSupportCreateRequest → global::FreshCart.Common.Dto.Support.SupportCreateInputDto
- global::FreshCart.Common.Requests.Post.Support.ReplySupportMessageRequest → global::FreshCart.Common.Dto.Support.SupportMessageInputDto
- global::FreshCart.Common.Requests.Put.Support.SetStatusSupportStatusRequest → global::FreshCart.Common.Dto.Support.SupportStatusInputDto

## Tax

- BranchTaxSettings → global::FreshCart.Common.Dto.Tax.BranchTaxSettingsDto
- global::FreshCart.Common.Dto.Tax.BranchTaxSettingsDto → global::FreshCart.Common.Responses.Get.Tax.BranchTaxSettingsResponse
- BranchTaxRequest → global::FreshCart.Common.Dto.Tax.BranchTaxRequestDto
- global::FreshCart.Common.Dto.Tax.BranchTaxRequestDto → global::FreshCart.Common.Responses.Get.Tax.BranchTaxRequestResponse
- CheckoutTaxSummary → global::FreshCart.Common.Dto.Tax.CheckoutTaxSummaryDto
- global::FreshCart.Common.Dto.Tax.CheckoutTaxSummaryDto → global::FreshCart.Common.Responses.Get.Tax.CheckoutTaxSummaryResponse
- ShipmentTaxSummary → global::FreshCart.Common.Dto.Tax.ShipmentTaxSummaryDto
- global::FreshCart.Common.Dto.Tax.ShipmentTaxSummaryDto → global::FreshCart.Common.Responses.Get.Tax.ShipmentTaxSummaryResponse
- OrderTaxLine → global::FreshCart.Common.Dto.Tax.OrderTaxLineDto
- global::FreshCart.Common.Dto.Tax.OrderTaxLineDto → global::FreshCart.Common.Responses.Get.Tax.OrderTaxLineResponse
- TaxAmounts → global::FreshCart.Common.Dto.Tax.TaxAmountsDto
- global::FreshCart.Common.Dto.Tax.TaxAmountsDto → global::FreshCart.Common.Responses.Get.Tax.TaxAmountsResponse
- ProductTaxSettings → global::FreshCart.Common.Dto.Tax.ProductTaxSettingsDto
- global::FreshCart.Common.Dto.Tax.ProductTaxSettingsDto → global::FreshCart.Common.Responses.Get.Tax.ProductTaxSettingsResponse
- ProductTaxRequest → global::FreshCart.Common.Dto.Tax.ProductTaxRequestDto
- global::FreshCart.Common.Dto.Tax.ProductTaxRequestDto → global::FreshCart.Common.Responses.Get.Tax.ProductTaxRequestResponse
- global::FreshCart.Common.Dto.Tax.BranchTaxInputDto → BranchTaxRequest
- global::FreshCart.Common.Dto.Tax.ProductTaxInputDto → ProductTaxRequest
- global::FreshCart.Common.Requests.Put.Tax.SetBranchTaxRequest → global::FreshCart.Common.Dto.Tax.BranchTaxInputDto
- global::FreshCart.Common.Requests.Put.Tax.SetProductTaxRequest → global::FreshCart.Common.Dto.Tax.ProductTaxInputDto

## Validation

- global::FreshCart.Common.Requests.Get.Validation.SearchLookupRequest → global::FreshCart.Common.Dto.Validation.LookupInputDto
- global::FreshCart.Common.Requests.Get.Validation.SearchCandidatesLookupRequest → global::FreshCart.Common.Dto.Validation.LookupInputDto
