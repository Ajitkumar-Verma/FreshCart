# FreshCart UI workflow guide

## Customer pages

| Page | Purpose and actions |
| --- | --- |
| Products | Search/filter product cards; open a product by its name/image; add to cart or buy now. |
| Product details | View gallery, pack choices, price, quantity, GST information, wishlist and reviews. |
| Shopping cart | Select individual products or select/deselect all; update quantities; delete; save to a wishlist; see the selected subtotal. |
| Checkout | Purchase selected cart products with address, dispatch branch, delivery date/time, available coupons and payment choice. |
| Buy now | Purchase one product directly, preserving the saved cart. |
| Your orders | Search/filter purchases; view product lines and open order details, invoice or print summary. |
| Order details | See the recorded delivery address, payment, totals, included GST, shipments and product links. Open support, tracking, returns, refunds, review and cancellation actions. |
| Invoice | Preview the real API PDF, download it, or print the recorded purchase invoice. |
| Order summary | Print/save a separate summary with delivery, payment, products and GST-inclusive totals. |
| Notifications | View updates; mark messages read; the header bell shows a red unread-count badge. |

## Multiple-product purchase

~~~mermaid
flowchart LR
    A[Product cards] --> B[Shopping cart]
    B --> C[Select products and quantities]
    C --> D[Selected subtotal]
    D --> E[Checkout: address and delivery]
    E --> F[Selected-product coupons and payment]
    F --> G[Server verifies stock, prices and GST]
    G --> H[One purchase with shop shipments]
    H --> I[Order details and invoice]
    H --> J[Unselected products remain in cart]
~~~

The cart subtotal covers checked products only. Delivery charges and discounts are confirmed by the API after delivery selections are complete. Existing prices include GST; GST is shown as a breakdown and is not charged twice. Products from different currencies cannot share one checkout. Up to 200 different cart products can be selected per checkout.

Unchecking a product does not delete it. Save for later first saves the product to an existing wishlist, then removes its cart row; if saving fails, the product remains in the cart. An unavailable selected product blocks checkout. Stale selections are rejected by the API, not silently replaced with other products.

## Management workflow

Shops, branches, products, variants, categories, inventory, delivery zones/time windows, coupons, accounts, team membership and moderation use shared searchable tables or resource panels. Tables have sortable column headers, named rows and a three-dot menu. Click a supported editable row to edit it. View details and delete confirmations open dialogs. Inventory and moderation expose supported stock/settlement actions rather than inventing delete operations absent from the API.

Use the plus action above a grid/resource section to add a record. Editors live in separate files; the management page selects panels, and reusable controls own the dialog, table and confirmation behavior. Product details, variants, images and GST settings open within the product editor. Setup readiness, GST configuration, reports and customer-service workflows retain their specialized controls.

API failures show a dismissible message at the bottom left for five seconds, including failures while a modal is open. Field validation remains beside the form. Dialogs trap focus through the browser's native dialog control, support Escape/close, and return focus to the launching control. Save actions disable their form while submitting.

## Source map

| Folder/file | Responsibility |
| --- | --- |
| frontend/src/pages | Route-level pages; ManagementPage selects resource panels. |
| frontend/src/pages/management | Resource-specific management state, loading and actions. |
| frontend/src/pages/management/forms | Separate shop, branch, product, variant, stock, delivery, coupon and account form components. |
| frontend/src/pages/forms | Category and team-member form components. |
| frontend/src/components/ui | Reusable table, row menu, modal, confirmation and toast controls. |
| frontend/src/components/cart | Cart rows, selected subtotal, wishlist save and checkout item rows. |
| frontend/src/components/checkout | Delivery/payment, coupon and totals components. |
| frontend/src/components/orders | Order cards, shipment cards, summaries and request/review forms. |
| frontend/src/features/cartSelection.js | Per-account, per-tab selected-cart state; does not supply authoritative prices. |
| src/FreshCart.Common/Orders/CheckoutRequest.cs | Optional selected variant IDs, as class get/set properties. |
| src/BusinessLayer/FreshCart.Service/Shopping/CartSelection.cs | Validates selected IDs against the owned cart. |
| src/BusinessLayer/FreshCart.Service/Orders/OrderService.cs | Authoritative checkout, selected-cart removal and idempotency. |

## Local setup and verification

The application remains on .NET 8 and Windows CRLF. No new tracked test files were added. Build the API and frontend after updating. The five modified SQL read procedures add image/product-link metadata; apply them with the database project when setting up another database. They have been applied to the configured local development database. Restart the API through Visual Studio to load the updated checkout contract and service code, then refresh the browser.

Validation includes API/frontend/database builds, the existing coding-standards and frontend checks, existing checkout/document/PDF/email regression checks, and disposable selected-checkout checks. Selected checkout checks cover partial totals, coupon scope, invalid/stale selections, preservation of unchecked products and identical-request replay. Browser checks cover the multi-product cart, selected checkout, order details, invoice page, support dialog and management row editor. The preview uses disposable sample data; real customer orders and real payment providers are not used for verification.


## Refined resource workflows

Advanced filters now open a shared popup. Choose fields and click Apply to close the popup and filter results. Reopen it to see the current selections. Reset clears the filters; a browser refresh restores defaults. In the header, enter a product name, description, shop, category or SKU and press Enter or click the search icon.

Wishlists now open separate list, detail, create/edit and add-product pages. Open a named product row in management to reach its overview; choose Details, Packs & prices, GST or Images. Inactive products remain available by name in the authorized management grid.

Details show curated names and business information instead of raw IDs or internal flags. Grid columns and toolbar positions stay fixed for empty search results. Create/Add appears beside Search in each grid, including the paired zones/time-window grids. Product pages request eight compact cards, four per row at laptop widths, with a separate pagination row and a 24px gap. The storefront uses a forest/leaf produce palette with white panels and consistent medium controls. See [frontend rules](FRONTEND_ARCHITECTURE_RULES.md) for the implementation contract.


## Local API version and product loading

If GET /api/products/managed returns 404, check that the running Swagger includes that exact list route; the older managed/{productId} detail route alone does not provide the list. Rebuild and restart the API that owns port 5089. The catalog now shows loading state and a visible Retry action when it cannot load, rather than silently presenting an empty grid. Shops and Branches are equal full-width grids stacked in order, with the branch shop selector inside its toolbar.

## Your profile and delivery addresses

Open Account → Your profile to see your picture, name, email and phone. Choose a card for Personal details, Profile picture, Change password, Email verification, Active sign-ins or Delivery addresses. Each opens its own page; Cancel and breadcrumbs return without saving.

On Profile picture, select a JPEG/PNG up to 10 MB, crop/zoom the visible area, choose Use this crop, review the preview and Save picture. The saved photo appears in the profile and account header after refresh/sign-in too. Remove picture opens a separate confirmation page and restores initials. Pictures are available only to the signed-in owner.

Delivery addresses starts with a searchable grid. Add address opens a new page; a row opens details. Its three-dot menu opens View, Edit, Make default or Delete. Default and Delete require confirmation on a dedicated page. Existing order snapshots retain their original shipping details. After saving, return to the list and continue checkout.

Flow: Account → Profile overview → Selected action page → Save/confirm → Profile overview. Account → Delivery addresses → Add / View → Edit / Set default / Delete → Saved addresses → Checkout.

## Changing order status

Administrators: Administration → Customer orders → Open order. The dedicated page shows Update shipment status first. For each shop, choose Next status, optionally enter a note, then click Update status. Shop staff use Shop desk → Shop orders and the same controls for their authorized shop.

Supported progression is New → Confirmed → Preparing → Ready → Out for delivery → Delivered. New or Confirmed shipments can also be cancelled. Delivered/Cancelled shipments have no further transitions. For multi-shop orders, update each shipment separately; the overall status follows their progress. The existing API records the change and queues the customer email/inbox update. Cash payment confirmation appears after delivery and does not replace shipment status updates.

Unread notifications have a sage highlight and an Unread label. Clicking the card saves its read state, restores the normal white surface and updates the bell count.

The whole order becomes Delivered only after every non-cancelled shipment is delivered. A partially delivered order stays in progress. Cash confirmation also checks every shipment, including older orders whose overall status was set too early. The next shipment status update repairs an older premature Delivered status. No historical orders are changed merely by viewing them.

## Cropping a profile photo and tracing a failed save

Profile → Profile picture → Choose file → drag/zoom or use the position sliders → Use this crop → review the round preview → Save picture. Reset crop restores the original centered selection. Cancel cropping keeps the saved profile unchanged. Source JPEG/PNG files up to 10 MB are edited locally; the prepared upload is a 512 × 512 JPEG and must stay below the API's 2 MB limit. Large files, unsupported formats and unreadable image contents show validation messages.

Upload errors stay on the page and include the API trace ID as a support reference. The public HTTP 500 envelope intentionally hides the server exception. In Development, Error/Critical logs are also written to FreshCart.Api/App_Data/Diagnostics/errors.jsonl with the existing controller trace message and exception. The file is private, excluded from Git, and rotates to one previous file at about 1 MB. Override the directory with DevelopmentDiagnostics__Directory if needed. Restart the API after building, reproduce once, then match the support reference to the local log. Production logging remains deployment-managed; this file provider is not registered there.

The December 5 photo-upload HTTP 500 was traced to SQL Server error 1934: Auth_UserPictureSet had been manually deployed with QUOTED_IDENTIFIER OFF. The indexed AspNetUsers table requires the procedure to capture QUOTED_IDENTIFIER ON and ANSI_NULLS ON at creation/alteration. The local procedure was redeployed with both enabled. For future focused deployments, use DataLayer/FreshCart.Database/Scripts/Apply-ProfilePictureSupport.ps1 (Windows integrated authentication, explicit server/database) or publish the SQL project. The helper applies the required SET options and checks module metadata; it does not change existing photos.

## SMTP email and Identity index limits

These are separate setup tasks. SMTP delivers verification links, password-reset links and order/status emails. Configure the provider-supplied Smtp:Host, Port, EnableSsl, FromAddress, FromName and any required UserName/Password in local settings, User Secrets or deployment secrets. Set EmailVerification:VerifyUrl to the trusted storefront root without query/hash and PasswordRecovery:ResetUrl to the reset destination. Send a test email and follow the verification/reset link end to end. A configuration-presence check does not prove mail delivery.

Identity index limits are fixed in the canonical SQL schema: LoginProvider uses nvarchar(128), while ProviderKey and token Name retain nvarchar(450). The login/token natural indexes declare 1,156/1,172 bytes, below SQL Server 2016+'s 1,700-byte limit. Apply src/DataLayer/FreshCart.Database/Scripts/Apply-IdentityIndexLimits.sql to existing databases after backup; it audits actual provider-name lengths, preserves unique constraints and rolls back without truncation on unsafe data. The configured development database was backed up, migrated and verified on December 6, 2026; System_IndexReadiness now passes. Each other deployment needs its own migration. See src/FreshCart.Api/README.Email.md for Windows User Secrets setup and a Gmail SMTP example.

Reference: https://learn.microsoft.com/en-us/sql/sql-server/maximum-capacity-specifications-for-sql-server

## Team member shows Application role required

Shop Staff/Manager is a role inside a shop; ShopStaff/ShopOwner/PlatformAdmin is application access checked before shop operations. A customer can be a shop team member while still lacking the application role. Changing Staff to Manager alone does not grant that access.

Sign in as a platform administrator, open Shop team, find the person, then use the three-dot row menu > Enable shop desk. The shared confirmation names the account and explains retained roles and shop restrictions. Confirm to grant ShopStaff and refresh the grid to Enabled. The same action is available in Users for an account without an eligible application role. Ask the person to sign out and sign in again. Shop owners/managers cannot grant application roles; they must contact a platform administrator. The action never creates a new account or discards customer access, and it does not assign additional shops.
