# FreshCart API and Swagger Guide

## Open the API reference

Follow the [Windows setup](GETTING_STARTED.md) to start the API in Development, then open `http://localhost:5089/swagger`. Swagger reads the XML comments generated from the controller source and displays endpoint summaries, parameters, request schemas, and response codes. The application currently enables Swagger only in Development.

For protected operations, select **Authorize** in Swagger and enter the access token returned by login or registration. Swagger formats it as an HTTP Bearer token. Registration, login, refresh, bootstrap, and public catalog operations accept requests without an access token. Refresh requires a valid refresh token in the body, and bootstrap requires its configured key in the header.

Registration and login now return both `accessToken` and `refreshToken`. Send the refresh token to `POST /api/auth/refresh` when the access token expires. Each successful refresh revokes the submitted token and returns a replacement pair; refresh tokens are opaque, expire after the configured `Jwt:RefreshTokenExpirationDays` value, and are stored only as SHA-256 hashes.

## Endpoints

| Method | Route | Access | Parameters | Success | Other documented responses |
| --- | --- | --- | --- | --- | --- |
| POST | `/api/auth/register` | Anonymous | JSON `RegisterRequest` | 200 `ApiResponse<AuthResponse>` | 400 validation, 409 email conflict, 500 server error |
| POST | `/api/auth/login` | Anonymous | JSON `LoginRequest` | 200 `ApiResponse<AuthResponse>` | 400 validation, 401 invalid credentials, 500 server error |
| POST | `/api/auth/refresh` | Anonymous with a valid refresh token | JSON `RefreshTokenRequest` containing the refresh token returned by login or registration | 200 `ApiResponse<AuthResponse>` with rotated access and refresh tokens | 400 validation, 401 expired/revoked/invalid refresh token, 500 server error |
| POST | `/api/superusers` | Platform administrator JWT | JSON `CreateSuperUserRequest` | 200 `ApiResponse<AuthResponse>` | 400 validation, 401 unauthenticated, 403 forbidden, 409 conflict, 500 server error |
| POST | `/api/superusers/bootstrap` | Anonymous with deployment key | JSON `CreateSuperUserRequest`; `X-Bootstrap-Key` header | 200 `ApiResponse<AuthResponse>` | 400 validation, 403 invalid key, 409 bootstrap/email conflict, 500 server error |
| GET | `/api/products` | Anonymous | Optional `shopId`, `categoryId`, `search`, `minimumPrice`, `maximumPrice`, `availableOnly` query parameters | 200 `ApiResponse<Product[]>` | 400 invalid filter, 500 server error |
| GET | `/api/products/{productId}` | Anonymous | GUID `productId` route parameter | 200 `ApiResponse<Product>` | 400 invalid ID, 404 missing product, 500 server error |
| POST | `/api/products` | Shop owner, shop staff, or platform administrator JWT | JSON `ProductCreateRequest` including an initial variant | 201 product and its initial variant | 400 validation, 401 unauthenticated, 403 shop access denied, 500 server error |
| PUT | `/api/products/{productId}` | Shop owner, shop staff, or platform administrator JWT | GUID `productId`; JSON `ProductUpdateRequest` | 200 updated product | 400 validation, 401 unauthenticated, 403 shop access denied, 404 product/category not found, 500 server error |
| DELETE | `/api/products/{productId}` | Shop owner, shop staff, or platform administrator JWT | GUID `productId` | 200 soft-deleted result | 401 unauthenticated, 403 shop access denied, 404 product not found, 500 server error |
| GET | `/api/products/{productId}/variants` | Anonymous | GUID `productId` | 200 active sale variants | 404 product not found, 500 server error |
| POST | `/api/products/{productId}/variants` | Shop owner, shop staff, or platform administrator JWT | GUID `productId`; JSON `ProductVariantRequest` | 201 created variant and location | 400 validation, 401 unauthenticated, 403 shop access denied, 404 product not found, 500 server error |
| GET | `/api/products/{productId}/variants/{variantId}` | Shop owner, shop staff, or platform administrator JWT | GUID `productId` and `variantId` | 200 managed variant | 401 unauthenticated, 403 shop access denied, 404 variant not found, 500 server error |
| PUT | `/api/products/{productId}/variants/{variantId}` | Shop owner, shop staff, or platform administrator JWT | GUID `productId` and `variantId`; JSON `ProductVariantRequest` | 200 updated variant | 400 validation, 401 unauthenticated, 403 shop access denied, 404 variant not found, 409 default variant conflict, 500 server error |
| DELETE | `/api/products/{productId}/variants/{variantId}` | Shop owner, shop staff, or platform administrator JWT | GUID `productId` and `variantId` | 200 soft-deleted result | 401 unauthenticated, 403 shop access denied, 404 variant not found, 409 default variant conflict, 500 server error |
| GET | `/api/categories` | Anonymous | None | 200 active category list | 500 server error |
| GET | `/api/categories/{categoryId}` | Anonymous | GUID `categoryId` route parameter | 200 active category | 404 category not found, 500 server error |
| POST | `/api/categories` | Platform administrator JWT | JSON `CategoryRequest` | 201 created category and location | 400 invalid category/parent, 401 unauthenticated, 403 forbidden, 409 slug conflict, 500 server error |
| PUT | `/api/categories/{categoryId}` | Platform administrator JWT | GUID `categoryId`; JSON `CategoryRequest` | 200 updated category | 400 invalid category/parent, 401 unauthenticated, 403 forbidden, 404 category not found, 409 slug conflict, 500 server error |
| DELETE | `/api/categories/{categoryId}` | Platform administrator JWT | GUID `categoryId` | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 category not found, 500 server error |
| GET | `/api/shops` | Anonymous | None | 200 approved shops | 500 server error |
| GET | `/api/shops/mine` | Shop owner, shop staff, or platform administrator JWT | None | 200 shops the caller manages | 401 unauthenticated, 403 forbidden, 500 server error |
| GET | `/api/shops/{shopId}` | Shop owner, shop staff, or platform administrator JWT | GUID `shopId` | 200 managed shop | 401 unauthenticated, 403 forbidden, 404 shop not found, 500 server error |
| POST | `/api/shops` | Shop owner or platform administrator JWT | JSON `ShopRequest` | 201 created shop in pending approval | 400 validation, 401 unauthenticated, 403 forbidden, 409 slug conflict, 500 server error |
| PUT | `/api/shops/{shopId}` | Shop owner, shop staff, or platform administrator JWT | GUID `shopId`; JSON `ShopRequest` | 200 updated shop | 400 validation, 401 unauthenticated, 403 forbidden, 404 shop not found, 409 slug conflict, 500 server error |
| PUT | `/api/shops/{shopId}/status` | Platform administrator JWT | GUID `shopId`; JSON `ShopStatusRequest` | 200 updated approval state | 400 invalid status, 401 unauthenticated, 403 forbidden, 404 shop not found, 500 server error |
| PUT | `/api/shops/{shopId}/platform-fee` | Platform administrator JWT | GUID `shopId`; JSON `PlatformFeeRequest` (`platformFeePercent` from 0 through 100) | 200 updated shop commission percentage | 400 invalid percentage, 401 unauthenticated, 403 forbidden, 404 shop not found, 500 server error |
| DELETE | `/api/shops/{shopId}` | Shop owner, shop staff, or platform administrator JWT | GUID `shopId` | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 shop not found, 500 server error |
| GET | `/api/addresses` | Authenticated user | None | 200 user's addresses | 401 unauthenticated, 500 server error |
| GET | `/api/addresses/{addressId}` | Authenticated user | GUID `addressId` | 200 address owned by caller | 401 unauthenticated, 404 address not found, 500 server error |
| POST | `/api/addresses` | Authenticated user | JSON `AddressRequest` | 201 created address and location | 400 validation, 401 unauthenticated, 500 server error |
| PUT | `/api/addresses/{addressId}` | Authenticated user | GUID `addressId`; JSON `AddressRequest` | 200 updated address | 400 validation, 401 unauthenticated, 404 address not found, 500 server error |
| PUT | `/api/addresses/{addressId}/default` | Authenticated user | GUID `addressId` | 200 selected default address | 401 unauthenticated, 404 address not found, 500 server error |
| DELETE | `/api/addresses/{addressId}` | Authenticated user | GUID `addressId` | 200 soft-deleted result | 401 unauthenticated, 404 address not found, 500 server error |
| GET | `/api/cart` | Authenticated user | None | 200 cart, items, current line totals, subtotal, and availability | 401 unauthenticated, 500 server error |
| POST | `/api/cart/items/{productVariantId}` | Authenticated user | GUID `productVariantId`; JSON `CartItemRequest` | 200 updated cart | 400 validation, 401 unauthenticated, 404 unavailable product variant, 500 server error |
| PUT | `/api/cart/items/{productVariantId}` | Authenticated user | GUID `productVariantId`; JSON `CartItemRequest` | 200 updated cart | 400 validation, 401 unauthenticated, 404 cart item not found, 500 server error |
| DELETE | `/api/cart/items/{productVariantId}` | Authenticated user | GUID `productVariantId` | 200 updated cart | 401 unauthenticated, 404 cart item not found, 500 server error |
| GET | `/api/wishlists` | Authenticated user | None | 200 owned wishlists | 401 unauthenticated, 500 server error |
| POST | `/api/wishlists` | Authenticated user | JSON `WishlistRequest` | 201 created wishlist and location | 400 validation, 401 unauthenticated, 409 name conflict, 500 server error |
| GET | `/api/wishlists/{wishlistId}` | Authenticated user | GUID `wishlistId` | 200 owned wishlist | 401 unauthenticated, 404 wishlist not found, 500 server error |
| PUT | `/api/wishlists/{wishlistId}` | Authenticated user | GUID `wishlistId`; JSON `WishlistRequest` | 200 renamed wishlist | 400 validation, 401 unauthenticated, 404 wishlist not found, 409 name conflict, 500 server error |
| DELETE | `/api/wishlists/{wishlistId}` | Authenticated user | GUID `wishlistId` | 200 soft-deleted result | 401 unauthenticated, 404 wishlist not found, 500 server error |
| GET | `/api/wishlists/{wishlistId}/items` | Authenticated user | GUID `wishlistId` | 200 currently visible saved products | 401 unauthenticated, 404 wishlist not found, 500 server error |
| POST | `/api/wishlists/{wishlistId}/items/{productId}` | Authenticated user | GUID `wishlistId`, `productId` | 200 saved result | 401 unauthenticated, 404 wishlist/product not found, 500 server error |
| DELETE | `/api/wishlists/{wishlistId}/items/{productId}` | Authenticated user | GUID `wishlistId`, `productId` | 200 soft-deleted result | 401 unauthenticated, 404 wishlist item not found, 500 server error |
| GET | `/api/shops/{shopId}/branches` | Anonymous | GUID `shopId` | 200 active approved shop branches | 500 server error |
| GET | `/api/shops/{shopId}/branches/{branchId}` | Shop owner, shop manager, or platform administrator JWT | GUID `shopId`, `branchId` | 200 managed branch | 401 unauthenticated, 403 forbidden, 404 branch not found, 500 server error |
| POST | `/api/shops/{shopId}/branches` | Shop owner, shop manager, or platform administrator JWT | JSON `ShopBranchRequest` | 201 created branch | 400 validation, 401 unauthenticated, 403 forbidden, 500 server error |
| PUT | `/api/shops/{shopId}/branches/{branchId}` | Shop owner, shop manager, or platform administrator JWT | JSON `ShopBranchRequest` | 200 updated branch | 400 validation, 401 unauthenticated, 403 forbidden, 404 branch not found, 500 server error |
| DELETE | `/api/shops/{shopId}/branches/{branchId}` | Shop owner, shop manager, or platform administrator JWT | GUID `shopId`, `branchId` | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 branch not found, 500 server error |
| GET | `/api/delivery-zones?postalCode={postalCode}` | Anonymous | Postal code | 200 approved shops serving the postal code | 400 invalid postal code, 500 server error |
| GET | `/api/shops/{shopId}/branches/{branchId}/delivery-zones` | Shop owner, manager, or platform administrator JWT | Branch GUID | 200 branch delivery zones | 401 unauthenticated, 403 forbidden, 404 branch not found |
| POST | `/api/shops/{shopId}/branches/{branchId}/delivery-zones` | Shop owner, manager, or platform administrator JWT | JSON `DeliveryZoneRequest` | 201 delivery zone created | 400 validation, 401 unauthenticated, 403 forbidden, 404 branch not found |
| PUT | `/api/shops/{shopId}/branches/{branchId}/delivery-zones/{zoneId}` | Shop owner, manager, or platform administrator JWT | JSON `DeliveryZoneRequest` | 200 updated delivery zone | 400 validation, 401 unauthenticated, 403 forbidden, 404 zone not found |
| DELETE | `/api/shops/{shopId}/branches/{branchId}/delivery-zones/{zoneId}` | Shop owner, manager, or platform administrator JWT | Zone GUID | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 zone not found |
| GET | `/api/shops/{shopId}/branches/{branchId}/delivery-slots` | Shop owner, manager, or platform administrator JWT | Branch GUID | 200 configured delivery time windows | 401 unauthenticated, 403 forbidden, 404 branch not found |
| GET | `/api/delivery-slots?branchId={guid}&date={yyyy-MM-dd}` | Anonymous | Branch GUID and UTC service date (today through 14 days ahead) | 200 available dated slots with capacity and reserved count | 400 invalid date/branch, 500 server error |
| POST | `/api/shops/{shopId}/branches/{branchId}/delivery-slots` | Shop owner, manager, or platform administrator JWT | JSON `DeliverySlotRequest` | 201 delivery time window created | 400 validation, 401 unauthenticated, 403 forbidden, 404 branch not found |
| PUT | `/api/shops/{shopId}/branches/{branchId}/delivery-slots/{slotId}` | Shop owner, manager, or platform administrator JWT | JSON `DeliverySlotRequest` | 200 updated delivery time window | 400 validation, 401 unauthenticated, 403 forbidden, 404 slot not found |
| DELETE | `/api/shops/{shopId}/branches/{branchId}/delivery-slots/{slotId}` | Shop owner, manager, or platform administrator JWT | Slot GUID | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 slot not found |
| GET | `/api/shops/{shopId}/memberships` | Shop owner or platform administrator JWT | GUID `shopId` | 200 active memberships | 401 unauthenticated, 403 forbidden, 500 server error |
| POST | `/api/shops/{shopId}/memberships` | Shop owner, shop staff, or platform administrator JWT; service authorizes owner/manager | JSON `ShopMembershipRequest` (`Staff` or `Manager`) | 201 membership created | 400 validation, 401 unauthenticated, 403 forbidden, 409 membership exists, 500 server error |
| PUT | `/api/shops/{shopId}/memberships/{membershipId}` | Shop owner, shop staff, or platform administrator JWT; service authorizes owner/manager | JSON `ShopMembershipRequest` | 200 membership updated | 400 validation, 401 unauthenticated, 403 forbidden, 404 membership not found, 500 server error |
| DELETE | `/api/shops/{shopId}/memberships/{membershipId}` | Shop owner, shop staff, or platform administrator JWT; service authorizes owner/manager | GUID membership ID | 200 deactivated/soft-deleted result | 401 unauthenticated, 403 forbidden, 404 membership not found, 500 server error |
| GET | `/api/shops/{shopId}/inventory` | Shop owner, shop staff, shop manager, or platform administrator JWT | GUID `shopId` | 200 branch inventory rows | 401 unauthenticated, 403 forbidden, 500 server error |
| GET | `/api/shops/{shopId}/inventory/low-stock` | Shop owner, shop staff, shop manager, or platform administrator JWT | GUID `shopId` | 200 inventory at or below reorder level | 401 unauthenticated, 403 forbidden, 500 server error |
| POST | `/api/shops/{shopId}/inventory/branches/{branchId}/variants/{productVariantId}` | Shop owner, shop staff, shop manager, or platform administrator JWT | Branch and variant GUIDs | 201 empty inventory row | 401 unauthenticated, 403 forbidden, 404 branch/variant not found, 409 inventory exists, 500 server error |
| POST | `/api/shops/{shopId}/inventory/{inventoryId}/adjustments` | Shop owner, shop staff, shop manager, or platform administrator JWT | GUID `inventoryId`; JSON `InventoryAdjustmentRequest` | 200 updated inventory and movement | 400 validation, 401 unauthenticated, 403 forbidden, 404 inventory not found, 409 insufficient stock, 500 server error |
| GET | `/api/orders` | Authenticated customer | None | 200 customer's orders | 401 unauthenticated, 500 server error |
| POST | `/api/orders/checkout` | Authenticated customer | JSON `CheckoutRequest` with owned address, one branch/slot/date per cart shop, optional global coupon, and COD or Razorpay method | 201 server-priced order; dated capacity reserved atomically, inventory adjusted, cart cleared; Razorpay orders include `razorpayOrderId` and `razorpayKeyId` | 400 invalid request/payment method, 401 unauthenticated, 404 address not found, 409 stock/delivery/coupon/cart/capacity conflict, 500 server error |
| GET | `/api/orders/{orderId}` | Order owner, platform administrator, or operator of a participating shop JWT | GUID `orderId` | 200 order, shop deliveries, and purchased line items | 401 unauthenticated, 403 forbidden, 404 order not found, 500 server error |
| POST | `/api/orders/{orderId}/reorder` | Authenticated order owner | GUID `orderId` | 200 updated cart and list of products that are no longer available | 401 unauthenticated, 403 forbidden, 404 order not found, 500 server error |
| POST | `/api/orders/{orderId}/disputes` | Authenticated owner of a delivered order | GUID `orderId`; JSON `DisputeRequest` | 201 dispute created | 400 invalid reason, 401 unauthenticated, 403 not order owner, 409 order not delivered/already disputed, 500 server error |
| GET | `/api/orders/{orderId}/payment` | Order owner or platform administrator JWT | GUID `orderId` | 200 payment record and status | 401 unauthenticated, 403 forbidden, 404 order/payment not found, 500 server error |
| POST | `/api/orders/{orderId}/payment/cash-received` | Platform administrator JWT | JSON `CashPaymentConfirmationRequest` | 200 COD payment reconciled as paid | 400 invalid receipt reference, 401 unauthenticated, 403 forbidden, 404 order/payment not found, 409 not delivered or payment not pending COD, 500 server error |
| POST | `/api/orders/{orderId}/payment/razorpay/verify` | Authenticated order owner | JSON `RazorpayVerificationRequest` returned by Razorpay Checkout | 200 payment verified using the server-side HMAC signature and marked paid | 400 invalid signature, 401 unauthenticated, 404 order not found, 409 payment state conflict, 500 server error |
| POST | `/api/orders/{orderId}/refunds` | Authenticated order owner | JSON `RefundRequest` | 201 pending refund request | 400 invalid amount/reason, 401 unauthenticated, 404 order/payment not found, 409 payment not refundable or amount exceeds balance, 500 server error |
| GET | `/api/refunds/pending` | Platform administrator JWT | None | 200 pending refund requests | 401 unauthenticated, 403 forbidden, 500 server error |
| GET | `/api/disputes/pending` | Platform administrator JWT | None | 200 open disputes | 401 unauthenticated, 403 forbidden, 500 server error |
| PUT | `/api/disputes/{disputeId}/resolution` | Platform administrator JWT | Dispute GUID; JSON `DisputeResolutionRequest` | 200 status updated or dispute resolved | 400 invalid status/resolution, 401 unauthenticated, 403 forbidden, 404 dispute not found/closed, 500 server error |
| PUT | `/api/refunds/{refundId}/settlement` | Platform administrator JWT | JSON `RefundSettlementRequest` | 200 externally processed refund recorded | 400 invalid result/reference, 401 unauthenticated, 403 forbidden, 404 refund not found, 409 refund not pending, 500 server error |
| POST | `/api/orders/{orderId}/cancel` | Order owner | GUID `orderId` | 200 cancelled order summary | 401 unauthenticated, 404 order not found, 409 order cannot be cancelled, 500 server error |
| GET | `/api/shops/{shopId}/orders` | Shop owner, shop manager, or platform administrator JWT | GUID `shopId` | 200 shop order summaries | 401 unauthenticated, 403 forbidden, 500 server error |
| PUT | `/api/shops/{shopId}/orders/{shopOrderId}/status` | Shop owner, shop manager, or platform administrator JWT | JSON `OrderStatusRequest` | 200 updated shop order status | 400 validation, 401 unauthenticated, 403 forbidden, 404 order not found, 409 invalid transition, 500 server error |
| GET | `/api/products/{productId}/reviews` | Anonymous | GUID `productId` | 200 published reviews | 500 server error |
| GET | `/api/products/{productId}/images` | Anonymous | GUID `productId` | 200 product image URL metadata | 404 product not found, 500 server error |
| POST | `/api/products/{productId}/images` | Shop owner, staff, manager, or platform administrator JWT | JSON `ProductImageRequest` | 201 image URL metadata created | 400 validation, 401 unauthenticated, 403 forbidden, 404 product not found, 500 server error |
| POST | `/api/products/{productId}/images/upload` | Shop owner, staff, manager, or platform administrator JWT | `multipart/form-data`: image `file`, optional `altText`, `sortOrder` | 201 image stored locally and attached to the product; returned `/uploads/...` URL is publicly served | 400 unsupported/invalid image or size over 5 MiB, 401 unauthenticated, 403 forbidden, 404 product not found, 500 server error |
| PUT | `/api/products/{productId}/images/{imageId}` | Shop owner, staff, manager, or platform administrator JWT | JSON `ProductImageRequest` | 200 updated image metadata | 400 validation, 401 unauthenticated, 403 forbidden, 404 image not found, 500 server error |
| DELETE | `/api/products/{productId}/images/{imageId}` | Shop owner, staff, manager, or platform administrator JWT | Product and image GUIDs | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 image not found, 500 server error |
| PUT | `/api/products/{productId}/reviews/order-items/{orderItemId}` | Authenticated customer who received delivery | JSON `ProductReviewRequest` | 200 saved review | 400 validation, 401 unauthenticated, 403 purchase/delivery required, 500 server error |
| POST | `/api/products/{productId}/reviews/reports/{reviewId}` | Authenticated user other than the review author | Product and review GUIDs; JSON `ReviewReportRequest` | 201 review report submitted | 400 invalid reason, 401 unauthenticated, 404 review not found, 409 self-report/duplicate, 500 server error |
| GET | `/api/reviews/reports/pending` | Platform administrator JWT | None | 200 pending review reports | 401 unauthenticated, 403 forbidden, 500 server error |
| PUT | `/api/reviews/reports/{reportId}/resolution` | Platform administrator JWT | Report GUID; JSON `ReviewReportResolutionRequest` | 200 report resolved or dismissed | 400 invalid status, 401 unauthenticated, 403 forbidden, 404 report not found/already closed, 500 server error |
| PATCH | `/api/products/{productId}/reviews/moderation/{reviewId}?isPublished={bool}` | Platform administrator JWT | GUID `reviewId`, visibility query | 200 updated review | 401 unauthenticated, 403 forbidden, 404 review not found, 500 server error |
| DELETE | `/api/products/{productId}/reviews/mine/{reviewId}` | Review owner | GUID `productId`, `reviewId` | 200 soft-deleted result | 401 unauthenticated, 404 review not found, 500 server error |
| GET | `/api/notifications` | Authenticated user | None | 200 owned notifications | 401 unauthenticated, 500 server error |
| PUT | `/api/notifications/{notificationId}/read` | Notification owner | GUID `notificationId` | 200 updated notification | 401 unauthenticated, 404 notification not found, 500 server error |
| DELETE | `/api/notifications/{notificationId}` | Notification owner | GUID `notificationId` | 200 soft-deleted result | 401 unauthenticated, 404 notification not found, 500 server error |
| GET | `/api/coupons/validate?code={code}&subtotal={amount}&shopId={guid}` | Anonymous | Code, subtotal, optional shop GUID | 200 valid coupon | 400 invalid request, 404 coupon not found, 409 coupon cannot apply, 500 server error |
| GET | `/api/coupons` | Platform administrator JWT | None | 200 active coupons | 401 unauthenticated, 403 forbidden, 500 server error |
| POST | `/api/coupons` | Shop owner or platform administrator JWT | JSON `CouponRequest` | 201 coupon created | 400 validation, 401 unauthenticated, 403 forbidden, 409 duplicate code, 500 server error |
| PUT | `/api/coupons/{couponId}` | Shop owner or platform administrator JWT | JSON `CouponRequest` | 200 coupon updated | 400 validation, 401 unauthenticated, 403 forbidden, 404 coupon not found, 409 duplicate code, 500 server error |
| DELETE | `/api/coupons/{couponId}` | Shop owner or platform administrator JWT | GUID `couponId` | 200 soft-deleted result | 401 unauthenticated, 403 forbidden, 404 coupon not found, 500 server error |
| GET | `/api/users` | Platform administrator JWT | None | 200 `ApiResponse<ManagedUserResponse[]>` | 401 unauthenticated, 403 forbidden, 500 server error |
| GET | `/api/users/{userId}` | Platform administrator JWT | GUID `userId` route parameter | 200 `ApiResponse<ManagedUserResponse>` | 401 unauthenticated, 403 forbidden, 404 user not found, 500 server error |
| GET | `/api/account/profile` | Authenticated user | None | 200 current user's profile | 401 unauthenticated, 404 account not found, 500 server error |
| PUT | `/api/account/profile` | Authenticated user | JSON `UserProfileRequest` | 200 updated own profile | 400 validation, 401 unauthenticated, 404 account not found, 409 email conflict, 500 server error |
| POST | `/api/users` | Platform administrator JWT | JSON `CreateManagedUserRequest` | 201 `ApiResponse<ManagedUserResponse>` and location | 400 validation/role, 401 unauthenticated, 403 forbidden, 409 email conflict, 500 server error |
| PUT | `/api/users/{userId}` | Platform administrator JWT | GUID `userId`; JSON `UpdateManagedUserRequest` | 200 `ApiResponse<ManagedUserResponse>` | 400 validation, 401 unauthenticated, 403 forbidden, 404 user not found, 409 email conflict, 500 server error |
| DELETE | `/api/users/{userId}` | Platform administrator JWT | GUID `userId` route parameter | 200 `ApiResponse<UserDeletionResponse>`; account is soft-deleted | 401 unauthenticated, 403 forbidden, 404 user not found, 409 self-delete/last admin conflict, 500 server error |
| GET | `/api/shops/{shopId}/reports/sales?fromDate={date}&toDate={date}` | Shop owner, manager, staff, or platform administrator JWT; service checks shop access | Shop GUID and inclusive date range (maximum 366 days) | 200 sales subtotal, delivery fees, allocated discounts, gross total, and order count | 400 invalid date range, 401 unauthenticated, 403 shop access denied, 500 server error |
| GET | `/api/shops/{shopId}/reports/popular-products?fromDate={date}&toDate={date}&take={count}` | Shop owner, manager, staff, or platform administrator JWT; service checks shop access | Shop GUID, inclusive date range, optional `take` from 1 through 100 | 200 ranked product quantities, sales totals, and order counts | 400 invalid date range/limit, 401 unauthenticated, 403 shop access denied, 500 server error |
| GET | `/api/reports/platform/sales?fromDate={date}&toDate={date}` | Platform administrator JWT | Inclusive date range (maximum 366 days) | 200 platform subtotal, delivery fees, discounts, gross total, and order count | 400 invalid date range, 401 unauthenticated, 403 forbidden, 500 server error |
| GET | `/api/audit-logs?actorUserId={guid}&entityName={name}&action={action}&fromDate={date}&toDate={date}&take={count}` | Platform administrator JWT | Optional actor/entity/action/date filters; optional `take` from 1 through 200 | 200 matching audit entries, newest first | 400 invalid date range/limit, 401 unauthenticated, 403 forbidden, 500 server error |

The user creation API assigns `Customer` when no role is supplied. It also accepts `ShopOwner` and `ShopStaff`; `PlatformAdmin` accounts must be created through `/api/superusers`. User profile updates do not change passwords or roles. Deactivation sets `IsDeleted` and audit fields; it never removes the database row. The API prevents the current administrator from deactivating their own account and preserves at least one active platform administrator.

All endpoints use a consistent `ApiResponse<T>` envelope. It contains the HTTP `status`, a `success` flag, an optional error `code`, a localized `message`, `data`, `traceId`, and `path`. Success responses put the operation result in `data`; error responses set `success` to `false`, provide an error code, and set `data` to `null`. Validation, application, authentication, and authorization errors use this same shape. For example, a missing user returns HTTP 404 and a body containing `"status": 404`.

## Checkout, payments, and refunds

1. Send `POST /api/orders/checkout` with the customer token, an owned `addressId`, and one `shops` entry per cart shop. Each entry supplies `shopId`, `branchId`, `deliverySlotId`, and `deliveryDate` (`YYYY-MM-DD`). Set `paymentMethod` to `0` for cash on delivery or `1` for Razorpay. The `couponCode` is optional.
2. **Cash on delivery.** The payment stays pending until a platform administrator confirms receipt after delivery through `POST /api/orders/{orderId}/payment/cash-received`.
3. **Razorpay.** Configure `Razorpay:KeyId` and `Razorpay:KeySecret` in User Secrets or environment variables. Checkout returns `data.razorpayOrderId` and `data.razorpayKeyId`. After the customer completes Razorpay Checkout, send `razorpayOrderId`, `razorpayPaymentId`, and `razorpaySignature` to `POST /api/orders/{orderId}/payment/razorpay/verify`. The API verifies the signature before marking the payment paid.
4. **Refunds.** A customer with an eligible payment can open a request at `POST /api/orders/{orderId}/refunds`. A platform administrator processes the refund externally, then records the result at `PUT /api/refunds/{refundId}/settlement`.

## Backend capabilities and configuration

- Configured delivery time windows are offered as dated slots for the requested day. Availability counts non-cancelled shop orders for that slot and date. Checkout creates the dated reservation under a SQL lock and rejects a full slot; cancellation releases capacity by changing the shop order status. Dates are accepted from today through 14 days ahead.
- Product images may be entered as URLs or uploaded as PNG, JPEG, GIF, or WebP files up to 5 MiB. Uploads are stored in `ImageStorage:Directory` (default `App_Data/ProductImages`) and served under `/uploads`. Set `ImageStorage:MaximumBytes` to configure a lower upload limit.
- SMTP order-confirmation emails use `Smtp:Host`, `Smtp:Port`, `Smtp:EnableSsl`, `Smtp:UserName`, `Smtp:Password`, `Smtp:FromAddress`, and `Smtp:FromName`. SMTP credentials belong in User Secrets or environment variables. If SMTP is not configured, order emails remain in the durable queue until delivery is configured. Shop sales, popular product, and platform sales reports use order snapshots. Successful authenticated non-read API operations are recorded in `AuditLogs`; coupon use is recorded during checkout; low-stock items are available through the shop inventory endpoint.
- Customer disputes and review reports are persisted and can be resolved by platform administrators. Disputes currently apply to delivered orders and are limited to one active dispute per customer order.
- ASP.NET Identity claims, login, role assignment, and token tables are intentionally accessed through authentication and administration workflows rather than generic CRUD endpoints.

## Keeping the reference accurate

- Add an XML `<summary>` for every controller action and `<param>` descriptions for every request parameter.
- Add XML `<response>` entries and `ProducesResponseType` attributes for each expected status. Specify a response type when the status includes a response body.
- Bind request values explicitly with `[FromBody]`, `[FromQuery]`, `[FromRoute]`, and `[FromHeader]` so Swagger shows where each value comes from.
- Keep endpoint behavior in the service layer. Controllers handle HTTP binding, status mapping, and localized error responses.
- Update this guide whenever a route, authorization requirement, parameter, or status response changes.

## Order documents, checkout preview, and queued notifications

The order API supports these operations.

| Method | Route | Access | Result |
| --- | --- | --- | --- |
| POST | `/api/orders/checkout/preview` | Authenticated customer | Current subtotal, delivery fee, discount, grand total, and currency |
| GET | `/api/orders/{orderId}/invoice` | Order owner or platform administrator | Purchase details, delivery snapshots, per-shop amounts, payment, refunds, and timeline |
| GET | `/api/orders/{orderId}/invoice/pdf` | Order owner or platform administrator | Printable PDF attachment |
| GET | `/api/order-emails` | Platform administrator | Latest 200 email delivery records |

Preview accepts the same `CheckoutRequest` as checkout. It validates current stock, delivery selections and capacity, and coupon eligibility. It reserves no capacity or stock. Checkout repeats those validations within its transaction.

### Purchase documents

New checkouts save the purchaser name and email, delivery recipient and address, shop and dispatch branch details, delivery date/time window, items, and per-shop discount allocation. The document number uses the order GUID to remain unique. Discounts are allocated only to eligible shops, with rounding reconciled to the customer order total.

The JSON document includes `historicalDetailsAvailable`. Older orders return `false` and omit unavailable purchaser/address snapshots. Their per-shop discount and grand total are nullable because the original allocation was not saved. Their recorded item prices and parent totals remain available.

Payment and fulfillment status are refreshed when a document is requested. `amountPaid` is the originally collected amount, `amountRefunded` is the completed refund total, and `amountDue` is the remaining collectible balance. Cancelled orders have zero amount due. Refunds preserve the original billed total. Cancelling an already paid order preserves its payment record for refund processing.

Invoice JSON and PDF responses use a private, no-store cache policy. PDF downloads use `application/pdf` with a download filename. JSON success and error responses retain `ApiResponse<T>`; successful file downloads return PDF bytes. Clients can open the download in their PDF viewer to print it. These purchase documents use the existing recorded amounts. New orders can include configured seller registration and the included-GST breakdown described below.

The existing order-detail response includes `document` for customers and platform administrators. Shop operators receive only shop orders they can manage, with `isShopScoped: true`, pre-discount totals for the visible shops, and no customer-wide document. The dedicated invoice endpoints return 404 for inaccessible orders.

### Order email delivery

Placement, Razorpay payment verification, cash receipt, shop fulfillment changes, customer cancellation, and refund settlement create an inbox entry and email queue record inside the same transaction as the business change. Repeating the current shop-order status returns the existing state without creating another status event.

Configure the existing `Smtp` settings to enable delivery. With SMTP unconfigured, email records remain queued. A scoped background worker uses a short read-committed claim transaction, commits before SMTP delivery, and claims messages using a five-minute lease and sends them with a 30-second timeout. Failed attempts retry with increasing delays and become failed after five unsuccessful sends. Messages for the same order are processed in sequence. SMTP transport can deliver a duplicate if the worker stops after sending and before recording success.

Optional settings use the `OrderNotifications` configuration section.

| Setting | Default | Purpose |
| --- | --- | --- |
| `Language` | `en` | Select `en` or `fr` notification templates |
| `FrontendUrl` | Empty | Absolute HTTP(S) storefront URL, up to 300 characters, used for a link to the Orders page |

Environment variable equivalents are `OrderNotifications__Language` and `OrderNotifications__FrontendUrl`. The configured language applies to all order notifications. Customer-specific language preferences can be added later.

The administrator email list reports `status` as 0 for pending, 1 for processing, 2 for sent, or 3 for failed. It also exposes attempt count and send time. Existing customer notification endpoints can list, mark read, and delete the generated inbox entries.

### Deploying and verifying

Build and publish the SSDT project before deploying the API. It adds `OrderDocuments`, `OrderEmails`, and their focused stored procedures. Existing order rows do not require historical data reconstruction. The API embeds a licensed Noto Sans font for PDF output. PDF labels currently use English; email and inbox templates support the configured English or French language.

Run the regression script from `src` after building the API and SQL project.

```powershell
./tests/Test-OrderDocuments.ps1
```

The script uses a uniquely named temporary LocalDB database, disposable accounts, and a local SMTP receiver. It verifies combined checkout totals, historical details, ownership, scoped shop access, payment preservation on cancellation, refunds, duplicate status handling, temporary SMTP failure retries, long multipage invoices, and legacy fallback. It removes its database on completion. SQL Server, SSDT/SqlPackage, PowerShell 7, and free local API/SMTP ports are required. Parameters allow a different server, ports, or SqlPackage path.

Coupon API values are 0 for percentage and 1 for fixed amount. The frontend Coupons panel uses these same values.

## Password recovery and changes

| Method | Route | Access | Body | Responses |
| --- | --- | --- | --- | --- |
| POST | `/api/auth/forgot-password` | Anonymous | `email` | 200, 400, 429, 500 |
| POST | `/api/auth/reset-password` | Anonymous | `email`, `token`, `newPassword` | 200, 400, 429, 500 |
| POST | `/api/auth/change-password` | Authenticated | `currentPassword`, `newPassword` | 200, 400, 401, 429, 500 |

Successful operations return the standard envelope with a localized `data.message`. Reset requests return a generic confirmation without exposing whether the account exists. Reset links expire in 30 minutes and become invalid after a password change or successful reset. Both operations revoke prior access and refresh sessions; sign in again. Passwords must contain 12–128 characters and differ from the previous password. Each endpoint limits requests to five per IP per 15 minutes per API instance. See [authentication configuration and client integration](AUTHENTICATION.md#forgot-reset-and-change-password) for SMTP, the trusted reset-page URL, Data Protection keys, deployment, and regression tests.
## Managed-shop coupon listing and frontend integration

`GET /api/coupons/managed` requires a ShopOwner or PlatformAdmin role. It returns active coupons only for shops the actor can manage, excluding platform-wide and unrelated-shop coupons. The service performs scope checks through the existing shop repository. Platform administrators continue to use `GET /api/coupons` for platform-wide management. Customers use `GET /api/coupons/available` for eligible offers for their own cart. The managed route returns 200, 401, 403, or 500 using the standard envelope and a private/no-store cache policy.

The frontend now exposes the order document/PDF, checkout preview/offers, notifications, password flows, customer-order administration and email delivery history. See the [UI page guide](../frontend/docs/UI_PAGES.md) for customer, shop and administrator entry points.
## Direct product purchase (Buy now)

These authenticated endpoints purchase a selected variant without creating, reading or changing a cart. Existing cart items, including the purchased variant, remain saved.

| Method | Route | Request | Result / statuses |
| --- | --- | --- | --- |
| GET | `/api/orders/direct/item?productVariantId={guid}&quantity={decimal}` | Selected variant and quantity | 200 server-priced item; 400, 401, 404, 500 |
| GET | `/api/coupons/direct?productVariantId={guid}&quantity={decimal}` | Selected variant and quantity | 200 eligible offers for this item; 400, 401, 404, 500 |
| POST | `/api/orders/direct/preview` | `DirectCheckoutRequest` | 200 checkout quote; 400, 401, 404, 409, 500 |
| POST | `/api/orders/direct/checkout` | `DirectCheckoutRequest` | 201 order summary; 400, 401, 404, 409, 500 |

Preview and checkout accept the following shape. Replace the illustrative GUIDs with the chosen product variant, an owned address, and delivery selections for that product's shop.

```json
{
  "item": {
    "productVariantId": "11111111-1111-1111-1111-111111111111",
    "quantity": 2
  },
  "addressId": "22222222-2222-2222-2222-222222222222",
  "shops": [{
    "shopId": "33333333-3333-3333-3333-333333333333",
    "branchId": "44444444-4444-4444-4444-444444444444",
    "deliverySlotId": "55555555-5555-5555-5555-555555555555",
    "deliveryDate": "2026-12-05"
  }],
  "couponCode": null,
  "paymentMethod": 0
}
```

Quantity defaults to 1 and must be between 0.001 and 9,999,999, within current stock limits. Payment method is 0 for COD or 1 for Razorpay. Delivery dates follow the existing today-through-14-days policy. The supplied shop must match the server-resolved product shop. Item price, currency, delivery fees, discount and grand total come from server data, never from client-supplied amounts.

The item endpoint returns the existing `CartItem` display shape without persisting a cart item. Its `isAvailable` indicates the product is publicly sellable; branch stock is checked during preview and checkout. Offer savings use only the selected item subtotal, never the saved-cart subtotal. Preview reserves nothing. Checkout revalidates product availability, address ownership, stock, capacity and coupon eligibility inside the existing order transaction, then creates the normal payment, document, stock movement and notification records. Existing invoice, payment verification, fulfillment and cancellation endpoints apply to the created order.

All JSON responses use `ApiResponse<T>`. Item and offer reads use private/no-store caching. The frontend prompts guests to sign in before protected calls, restores the selection, and requires an explicit Place order action. Checkout and payment submission are never replayed automatically after login.

Restart the running API to load the new routes. No new database objects or additional migration are required for direct purchase.

## Account and order lookups for management screens

| Method | Route | Access | Behavior |
| --- | --- | --- | --- |
| GET | `/api/shops/{shopId}/memberships/candidates?query={text}` | Shop owner, shop Manager or platform administrator, with membership management access for this shop | Up to 20 active accounts matching display name, email or exact account ID. Excludes the owner and existing non-deleted memberships. Empty query returns an empty list. |
| GET | `/api/orders/search?query={text}` | Platform administrator only | Up to 20 matching orders, newest first, or recent orders when the query is empty. Matches order number, exact order ID, purchaser name/email and any purchased product name. |

Queries are trimmed; non-empty queries must contain 2–160 characters. Search treats characters such as `%` literally. Both endpoints return `ApiResponse<T>` with private/no-store caching and 200, 400, 401, 403 or 500 responses. Authorization is checked before accessing lookup data. Account results expose `userId`, `displayName`, `email`, `applicationRoles` and `canUseShopDesk`; credentials are never returned. Membership list/create/update responses now additionally expose `userDisplayName` and `userEmail`. Invalid/deactivated accounts are rejected when adding a member.

Order results extend `OrderSummary` with `customerName`, `customerEmail`, `productName` and `itemCount` (number of order-item lines). `productName` is a representative product name; the UI shows a count for additional lines. Search matches every purchased product, regardless of which name is displayed. Purchaser labels come from the saved order document when present, with current account details used for legacy orders. Full purchase and payment details still require the existing authorized order endpoints.

Build and publish the updated SSDT project before restarting the API. This adds `Order_Search` and `ShopMembership_SearchCandidates` and updates `ShopMembership_GetByShop` and `ShopMembership_GetById`. No table changes or account/order data migration are required. Existing membership writes continue accepting IDs; the UI resolves those values from selected names.

## GST-inclusive pricing and payment availability

Product prices and delivery fees include GST. GST is extracted after eligible coupon discounts; it is never added again to the grand total. For example, a recorded gross price of INR 118 with an 18% configured GST rate has INR 100 taxable value and INR 18 included tax. Within the same state this is split into CGST and SGST (UTGST for applicable union territories); interstate delivery uses IGST. Each shop uses its selected dispatch branch registration and the delivery address state, so a combined order may contain different tax splits. Component rounding reconciles to each line and order total.

| Method | Route | Access / result |
| --- | --- | --- |
| GET, PUT | `/api/products/{productId}/tax` | Shop owner, shop Manager or platform administrator; reads/saves `gstRate` and `hsnCode` |
| GET, PUT | `/api/shops/{shopId}/branches/{branchId}/tax` | Same management access for this shop; reads/saves `gstin`, `deliveryGstRate` and `deliverySacCode` |
| GET | `/api/payments/options` | Authenticated; returns `cashOnDeliveryAvailable` and `razorpayAvailable`, never credentials |

GST settings endpoints return the standard envelope and 200, 400, 401, 403, 404 or 500. Reads use private/no-store caching. Rates are configurable from 0 to 100 with at most two decimal places; they are not selected automatically from a fixed tax slab. HSN accepts 4, 6 or 8 digits and is required for a non-zero product rate. A positive delivery rate requires a six-digit SAC and seller GSTIN. GSTIN format and state prefix are checked locally; this does not verify registration status with GSTN. UTGST selection is derived from the branch registration state. Currency for taxable checkout is INR.

Address create/update now accepts optional `stateCode`; address responses include it. The UI requires a named state/UT selection for saved addresses. Taxable checkout without a valid delivery state returns 409 `gst_address_state_required`; a positive tax rate without branch registration returns 409 `gst_configuration_missing`. Product storefront responses add `taxConfigured`, `gstRate` and `hsnCode`. Missing tax settings are distinct from a configured zero rate; existing prices remain unchanged and unconfigured lines are labeled as having no recorded GST breakdown.

Cart and direct checkout preview return `tax` containing aggregate values, `pricesIncludeTax: true`, configuration completeness and per-shop/item/delivery calculations. Immutable order documents save this same breakdown, including rates, HSN/SAC, seller GSTIN and supply-state names/codes. Order summaries add nullable `includedGstAmount`; old documents without a tax snapshot leave it unavailable. No tax is backfilled onto older purchases. Invoice JSON, browser printing and PDF use the saved snapshot. Settlement/refund display does not rewrite billed GST; automated tax credit notes and statutory GST-return/e-invoice filing are outside this purchase-document feature.

### Razorpay checkout errors

Previously a missing key or failed Razorpay HTTP response escaped as a generic 500. Checkout now returns HTTP 503 with `payment_not_configured`, `payment_credentials_invalid` or `payment_unavailable`, while preserving the cart and rolling back order, stock and coupon changes. An INR amount below 1 is rejected with 400 `payment_amount_invalid`. The gateway uses integer paise and the exact existing GST-inclusive grand total, and enforces a 30-second provider timeout. Response bodies and credentials are not exposed. Client signature verification and a matching captured provider payment are required before marking payment paid.

Configure the matching Razorpay key ID and secret with User Secrets or `Razorpay__KeyId` / `Razorpay__KeySecret`; the default endpoint remains `https://api.razorpay.com/v1/`. The checked-in and local configuration currently contain no Razorpay keys. Generate test-mode keys in your own dashboard for local verification; never commit the secret. See [Razorpay API key documentation](https://github.com/razorpay/markdown-docs/blob/master/payments/dashboard/account-settings/api-keys.md) and [order creation API](https://github.com/razorpay/markdown-docs/blob/master/api/orders/create.md).

Build and publish the updated SSDT project before restarting the API. It adds `ProductTaxSettings`, `BranchTaxSettings`, their focused procedures and nullable `Addresses.StateCode`; updates address/product reads and order summary reads; and retains existing order/document data. The new snapshots use the existing order-document storage.

Tax implementation references: [CBIC invoice particulars](https://cbic-gst.gov.in/gst-invoice-rules.html), [CBIC IGST explanation](https://cbic-gst.gov.in/pdf/e-version-gst-fliers/eflier-IGST-23062017.pdf), [official state-code list](https://docs.ewaybillgst.gov.in/apidocs/state-code.html), and [UTGST Act](https://www.indiacode.nic.in/bitstream/123456789/2252/1/A2017_14.pdf). Product classification and applicable rates must be configured from the seller's verified tax information.

## December 4 reliability, operations and support APIs

Publish the updated SSDT project and restart the .NET 8 API before using these routes. See [deployment/configuration and verification](REQUIREMENTS_IMPLEMENTATION.md). JSON successes/errors use the existing localized envelope. Protected reads use private/no-store caching. File downloads return file bytes on success and the JSON envelope on error.

### Persistent checkout and payment recovery

Both `POST /api/orders/checkout` and `POST /api/orders/direct/checkout` accept optional UUID `requestId`. New clients must generate one per purchase and retain it across retries. Success/replay retains HTTP 201 and the original order. Response fields additionally include `checkoutRequestId` and nullable `paymentMethod`; persisted payments expose `gatewayOrderId` separately from the eventual payment reference.

| Method / route | Access and result |
| --- | --- |
| GET `/api/orders/checkout/requests/{requestId}` | Owner only; 200 with `requestId`, `completed`, `inProgress`, `needsReconciliation` and optional original `order`; 404 outside the actor’s scope. |
| POST `/api/orders/{orderId}/payment/resume` | Owner only; checks provider capture before returning the existing gateway order/public key. Returns the current paid result without another charge; never recreates the order/stock. |
| POST `/api/payments/razorpay/webhook` | No bearer token; requires HMAC authentication over exact raw body and event identity. |

Reused identities with changed payload or quote return 409 `checkout_request_changed` / `checkout_quote_changed`; an active claim returns 409 `checkout_in_progress`. Unknown provider creation returns controlled 503 `payment_creation_pending`, retaining the identity for receipt lookup. Missing credentials/provider errors remain controlled 503 errors. Paid or cancelled/ineligible orders cannot start another charge; invalid recovery state returns 409 `payment_cannot_resume` / `payment_not_ready`.

Webhook requirements: maximum raw body 262,144 bytes; `X-Razorpay-Signature` is hexadecimal HMAC-SHA256 using `Razorpay:WebhookSecret`; `X-Razorpay-Event-Id` is required, at most 128 characters. Supported events are `payment.captured` and `order.paid`, reading `payload.payment.entity`. Amount (integer paise), currency, order and captured status must match. Invalid authentication returns 401; invalid event shape returns 400; conflicting identity or amount returns 409. Unknown local payment returns 503 so delivery can retry. Provider order identifiers and webhook event identities are compared exactly, including letter case. Valid duplicates return 200 without repeated financial changes/notifications; unrelated authenticated event types are acknowledged and ignored.

The existing Razorpay verification endpoint now also fetches the captured provider payment; callback signature alone cannot mark an authorized-but-uncaptured payment paid. Background polling reconciles pending saved payments. Actual late capture after cancellation updates money while retaining cancelled fulfillment. Refunded states do not move backward on late events.

### Health, readiness, inventory and refund visibility

| Method / route | Access and behavior |
| --- | --- |
| GET `/health/live` | Anonymous 200, coarse process liveness. |
| GET `/health/ready` | Anonymous 200 or controlled 503; database/current-schema readiness only, no connection/settings values. |
| GET `/api/readiness?shopId={optional}` | Platform administrator, or selected shop owner/Manager; 200 flags and runtime version. Omitted shop is administrator-only. |
| PUT `/api/shops/{shopId}/inventory/{inventoryId}/reorder-level` | Shop operator; `{ "reorderLevel": 10 }`, nonnegative up to 999,999,999; returns the current stock row. |
| GET `/api/orders/{orderId}/refunds` | Purchaser only; refund amounts/statuses/references without changing original billed amounts. |
| GET/PUT `/api/shops/{shopId}/orders/{shopOrderId}/tracking` | Shop operator with access to that specific shipment. |

Readiness distinguishes database/schema, provider, webhook, SMTP, password recovery, verification URL, durable key-path configuration and shop setup. Administrator Identity-index readiness reports declared key-width risks without modifying data. Integration flags confirm presence/basic configuration, not live-provider certification. `ready` aggregates required checks; optional integration/index findings remain visible separately.

Tracking fields are optional `carrierName` (120), `trackingReference` (160), `trackingUrl` (1,500), `deliveryException` (1,000) and `deliveryConfirmation` (250). URLs allow absolute HTTP(S), no credentials. Cancelled shipments reject updates; confirmation requires Delivered. Unchanged payloads do not queue duplicate messages. Tracking is included in owned order shipment views; financial snapshots are preserved. These are manual references/confirmation text, not a carrier API or photograph service.

Inventory reads return `isLowStock` for current quantity at or below the configured threshold. Repeated reads do not create messages; restocking resolves the active condition. Reports return nullable `currencyCode` (mixed/empty summaries have no single currency); popular products are grouped by currency. Shop sales use saved shipment discounts, preserving shop-specific coupon allocation. Legacy documents without allocation use the prior proportional fallback. Report dates are inclusive UTC dates. CSV exports use the loaded, permitted snapshot and neutralize formula-leading text.

### Returns

| Method / route | Access / request |
| --- | --- |
| GET/PUT `/api/shops/{shopId}/return-policy` | Operators read; owner/Manager/admin writes `enabled`, `windowDays`, `productIds`, `rules`, `instructions`. |
| GET/POST `/api/orders/{orderId}/returns` | Purchaser only; reads `{ requests, eligibleItems }`; creates with `orderItemId`, positive `quantity`, `reason` (max 500). |
| GET `/api/shops/{shopId}/returns` | Authorized shop operator, only that shop’s requests. |
| PUT `/api/shops/{shopId}/returns/{returnId}` | Operator; `status` and optional `note` (max 500); rejection requires a note. |
| POST `/api/orders/{orderId}/returns/{returnId}/refund` | Purchaser; links an available pending refund after goods are Received. Repeated linked requests return the same reference. |

All successful return operations return 200 envelopes. Invalid eligibility/transitions return 409; invalid policy/fields return 400; missing/other-customer or mismatched-shop requests return 404; unauthorized operators return 403.

Status values: Requested 0, Approved 1, Received 2, Rejected 3, Refund requested 4. Normal transitions are 0→1/3 and 1→2/3. Receiving paid goods can append 2 then 4 in the same transaction and create a pending refund reservation, capped by refundable captured money. No transfer, settlement, automatic restock or tax credit note occurs. `history` retains status, actor, time, note and refund reference. Record currency accompanies estimates. Quantity/value limits apply to all non-rejected requests. Policies start disabled; enabling requires 1–365 days, selected products, rules and instructions (each max 1,000). Eligibility uses current policy at request time.

### Email verification and sessions

| Method / route | Behavior |
| --- | --- |
| GET `/api/account/email-verification` | Owned `{ email, verified, canSend }`. |
| POST `/api/account/email-verification/send` | Sends an expiring account/email/credential-bound link through configured SMTP. |
| POST `/api/auth/verify-email` | Anonymous `{ email, token }`; returns verified on one successful use. |
| GET `/api/account/sessions` | Owned session families: `id`, `createdOn`, `lastRenewedOn`, `expiresAt`, `isCurrent`; no credentials/hashes. |
| DELETE `/api/account/sessions/{sessionId}` | Ends another owned session; rejecting current/invalid IDs with 400 and other-owned/nonactive IDs with 404. |
| DELETE `/api/account/sessions/others` | Ends all families except the current one. |

Verification send/confirm share the existing bounded password-operation rate limiter and can return 429. Links expire after 60 minutes and cannot be reused, used for another email/account, or survive an email/password version change. Invalid links return 400 `email_verification_invalid`; absent configuration returns controlled configuration failure; mail transport failure returns 503. Session revocation rejects outstanding access as well as refresh tokens immediately. Shopping is not gated on verification in this change. Configure `EmailVerification:VerifyUrl`, `EmailVerification:Language` and protected durable `DataProtection:KeyDirectory`; no request-controlled redirect URL is accepted.

### Paginated queries

Responses are `PageResult<T>` inside the envelope: `{ items, page, pageSize, hasMore }`. Page starts at 1 (max 100,000); size defaults to 20 (max 100); trimmed query max 160 characters. Stable tie-break ordering prevents duplicates for equal names/timestamps in an unchanged data set. Existing array routes remain compatible.

| GET route | Access / filters |
| --- | --- |
| `/api/products/page` | Anonymous; query, shopId, categoryId, minimumPrice, maximumPrice, availableOnly. |
| `/api/orders/page` | Purchaser’s history only; query matches number/product and optional numeric status 0–6. |
| `/api/orders/search/page` | Platform administrator; order/customer/product query and optional status. |
| `/api/shops/{shopId}/memberships/candidates/page` | Owner/Manager; name/email query (at least 2 characters for results), excluding owner/current members. |

Candidate and membership results additionally include `applicationRoles` and `canUseShopDesk`. A membership does not grant a global application role.

### Private order support

| Method / route | Behavior |
| --- | --- |
| GET/POST `/api/orders/{orderId}/support` | Purchaser/admin reads; purchaser creates with `subject` (3–200), `message` (5–2,000), optional owned `shopOrderId`. |
| GET `/api/shops/{shopId}/support` | Operators see only cases explicitly assigned to this shop’s shipment. |
| GET `/api/support/{caseId}` | Authorized case, newest-first attributed messages and attachment metadata. Equal timestamps use descending insertion order. |
| POST `/api/support/{caseId}/messages` | Participant reply `{ body }`, 1–2,000 characters. |
| PUT `/api/support/{caseId}/status` | Participant close/reopen, `{ status: 0 or 1 }`. |
| POST `/api/support/{caseId}/messages/{messageId}/attachments` | Multipart `file`, only on the actor’s own message in an open case. |
| GET `/api/support/{caseId}/attachments/{attachmentId}` | Participant-authorized attachment bytes; no public file URL. |

Participants are the purchaser, platform support and—only for a shipment case—that shop’s permitted operators. Whole-order cases are not readable by shop teams. Unauthorized case/file reads return 404; closed-case writes return 409. Attachment MIME and signature must match PNG/JPEG/PDF, up to 5 MiB; per-case limits are 10 files/25 MiB. Invalid uploads return 400; HTTP-size limits can reject oversized requests with 413. Successful JSON operations return 200. Files use generated safe filenames, attachment disposition, private/no-store and nosniff. Operator replies queue the purchaser notification in the same unit of work; SMTP delivery failure later does not erase the message.


## Selected cart checkout and storefront metadata

The cart preview and checkout requests accept optional `selectedProductVariantIds` (an array of 1–200 unique, nonempty GUIDs). Omitting the property retains the existing whole-cart contract. An explicit empty or duplicate selection returns 400. A selected variant missing from the authenticated customer's cart returns 409 with the existing cart-changed error. The server owns quantities, prices, stock, delivery charges, discount eligibility and GST calculations. Shops must match exactly the selected products' shops. Direct purchase rejects cart-selection IDs.

GET /api/coupons/available optionally accepts repeated `selectedProductVariantIds` query parameters. Offer eligibility and estimated savings use only those owned cart products. Omit the parameters to retain whole-cart offers. Invalid GUIDs or invalid selections return 400; a stale selected item returns 409.

POST /api/orders/checkout/preview and POST /api/orders/checkout use the same explicit selection. Successful checkout soft-deletes only purchased cart lines inside the existing transaction. Unselected lines and their quantities remain unchanged. Selected IDs are sorted into the checkout identity hash, so retrying an identical request ID replays the saved order while changing its selection returns 409.

Cart lines now include nullable `productId` and `imageUrl`; catalog products include nullable `imageUrl`. Order detail items include nullable current `productId` and `imageUrl` for product navigation without changing recorded names, quantities, prices or tax snapshots. Missing/deleted products retain historical text, and missing images have a storefront placeholder.


## Readable catalog management and search

GET /api/products/managed requires authentication and returns non-deleted products, including inactive products, only from shops the actor can manage. The service enumerates authorized shops and calls the named Product_GetManagedByShop read procedure. Anonymous requests return 401; an authenticated account with no manageable shops receives an empty list. The existing managed-product detail endpoint continues enforcing shop access.

Catalog product responses now include isActive, shopName and categoryName alongside imageUrl. The paged Browse_Products procedure also returns images, so product cards use the same actual image metadata as product details. Both unpaged search and paged query search match product name, description, shop name, category name or default-variant SKU. SQL wildcard characters %, _ and [ are escaped as literal input. Existing public activation, approval and stock/price/category filters remain enforced.

Admin audit-log responses add actorName and entityDisplayName, resolving related records for readable activity views. Technical keys remain in API contracts for compatibility and are not rendered by the frontend. Existing admin authorization and date/account/action filters are unchanged.

## Private profile pictures

All operations require a valid bearer session and derive the owner from its subject; there is no user-ID parameter. GET /api/account/profile now includes hasProfilePicture. Existing PUT profile fields are unchanged.

| Method | Route | Request / result |
| --- | --- | --- |
| GET | /api/account/profile/picture | JPEG/PNG bytes, no-store and nosniff; 404 when absent |
| POST | /api/account/profile/picture | multipart/form-data file, JPEG/PNG up to 2 MiB; 200 boolean envelope |
| DELETE | /api/account/profile/picture | Clear the picture; 200 boolean envelope, including when already absent |

Errors use the standard localized envelope: 400 invalid file (profile_picture_invalid) or multipart size/binding failure (validation_error), 401 absent/revoked session, 404 unavailable account/picture, 500 unexpected failure. The upload body limit includes 64 KiB of multipart overhead. File signatures and bounded stream reads are enforced by ProfilePictureService. Auth_UserPictureGet and Auth_UserPictureSet read/write only the current active account in AspNetUsers; profile responses never include the binary contents. Deploy the two nullable picture columns and stored procedures with the database project before starting the updated API. Photos are small private account data stored in the database and included in its backups.

Profile upload troubleshooting: an internal_error response with SQL error 1934 in the matching server log indicates an incorrectly deployed SQL module SET option. Auth_UserPictureSet must capture QUOTED_IDENTIFIER ON and ANSI_NULLS ON because AspNetUsers has filtered indexes. Publish the database project or run Scripts/Apply-ProfilePictureSupport.ps1 with explicit local server/database parameters. Keep the generic public 500 envelope; use its traceId to locate the private exception. Development errors are also recorded in the ignored App_Data/Diagnostics/errors.jsonl file.

## Automatic account email notifications

Successful customer registration, platform-administrator creation/bootstrap and managed-user creation now attempt welcome and configured verification emails after the account transaction commits. Successful reset-password and change-password operations attempt a security confirmation after password update/session revocation commits. API routes, envelopes and tokens are unchanged. Notification transport errors do not turn a completed write into an HTTP failure; rejected writes do not send confirmations. Forgot-password enumeration protection, verification expiry/replay protection and order-email retries retain their existing behavior. All messages use the shared configured SMTP sender; account notifications use the English/French catalogs.

## Enable existing-account shop desk access

PUT /api/users/{userId}/shop-desk-access accepts no body and is restricted to PlatformAdmin. It returns the existing ManagedUserResponse envelope (200), preserving current roles and adding ShopStaff only when no eligible ShopOwner/ShopStaff/PlatformAdmin role is present. Unknown/deleted accounts return 404, anonymous requests 401 and non-administrators 403. Configuration/unexpected failures return the existing generic 500 envelope. No shop ownership, membership, manager role or administrator privilege is granted. The service uses a serializable transaction; the canonical Auth_UserRoleCreate procedure creates/restores one audited assignment and safely ignores an already active assignment. The account must sign out/in or refresh its token to obtain the newly granted application role. Publish the updated procedure before deploying this API version.

## Optional phone and email editing

Email remains editable through PUT /api/users/{userId} (platform administrator) and PUT /api/account/profile (own profile). Optional phoneNumber accepts null, an empty string or whitespace within the 30-character input limit; these are stored as null. Non-empty values retain the framework phone-format validation and maximum length. Registration and managed-account creation use the same optional-phone rule. A changed normalized email updates the sign-in name, resets EmailConfirmed and rotates EmailVerificationVersion, invalidating the old verification link. An unchanged normalized email retains verification. Duplicate email returns 409; malformed email/non-empty phone returns 400. API clients normalize cleared phone fields to null before submission.

## Loyalty and operational reporting (10 December 2026)

- GET /api/loyalty: authenticated customer's available points and latest 200 ledger entries; balance includes all entries. No caller-supplied customer identifier.
- GET /api/shops/{shopId}/loyalty: participation for an authorized shop operator. PUT on the same path requires an explicit enabled boolean and owner/manager/admin resource permission; consent is audited. Missing enabled is a validation error.
- Checkout/direct-checkout requests accept rewardPoints (whole points, default 0). Quotes return rewardsEligible, rewardsAvailable, maximumRewardPoints, rewardPoints and estimatedPointsEarned. Orders expose rewardsRedeemed and rewardsEligible to the purchaser/admin. Shop-scoped details omit customer reward data. A coupon and redemption cannot be combined; balance and 10% cap are rechecked transactionally. Reward discounts use the existing included-GST and invoice calculation.
- GET /api/shops/{shopId}/reports/operations and /api/reports/platform/operations: inclusive fromDate/toDate UTC dates, maximum span 366 days. Platform requires PlatformAdmin; shop access is resource checked. Returns operational cohorts, currency-separated money and labeled current slot reference usage (maximum 1,000 rows, truncation flag).
- GET operations/export under either report base returns permission-checked, audited UTF-8 BOM text/csv. GET exports/sales returns audited sales CSV; shop scope also supports exports/products (top 100) and exports/stock (current snapshot). File success returns an attachment; errors retain the standard JSON envelope. Private no-store headers apply.

See [loyalty policy and release checks](../src/docs/LOYALTY_AND_REWARDS.md) and [report definitions and release checks](../src/docs/OPERATIONAL_REPORTING.md). Publish the changed SSDT project before API startup. No database deployment or live sending was performed.

### Field validation messages

A request rejected during model validation returns HTTP 400 with the standard response envelope and an additional `errors` object. Each key is a camel-case request field name and each value is an array of localized messages. Request-wide binding failures can appear only in the summary message. Unexpected exception details are never returned as field messages.

The web client reads `errors` through its shared API error handler. Forms using `ValidatedForm` can pass the resulting field messages to `FormField`.
