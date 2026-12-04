# FreshCart UI pages

The frontend uses reusable fields and buttons from `src/components/ui`, feature API clients under `src/apis`, and hash routes in `src/constants/routes.js`. It connects to `VITE_API_BASE_URL`, defaulting to `http://localhost:5089`.

| Screen / entry point | Connected functionality |
| --- | --- |
| Shop and category results | Search, category/price/availability filters, add items, Buy now, and open product details |
| Product details | Description, image gallery, pack/variant and quantity selection, prices, add to cart, Buy now, save to a wishlist, published reviews, report a review, and delete an owned review |
| Local shops | Approved shop information |
| Sign in / Create account | Authentication and registration with validation and loading/error feedback |
| Forgot password | Generic reset-email confirmation from the API |
| Reset password | Email-link token submission, new-password confirmation, expiry/error feedback, and sign-in after success |
| Profile | Edit contact details, change password, verify email, list active sign-ins and end other sessions |
| Addresses | Create, edit, delete, select a default delivery address, and choose a named state/UT for GST |
| Wishlists | Create, rename and delete lists; save/remove products, view products, and add saved products to the cart |
| Buy now → Direct checkout | Purchase the selected variant and quantity without using the cart; address, branch/date/time, eligible offers, coupon entry, final total, COD and Razorpay payment |
| Cart | Quantity changes, delivery address/date/branch/time selection, eligible coupon cards, manual coupon entry, coupon removal, authoritative checkout preview, cash on delivery and Razorpay checkout |
| Orders → Details & actions | Historical purchaser/address/shop/item details, per-shop totals and discounts, payment/refund/balance amounts, status timeline, invoice PDF download, print/save as PDF, reorder, eligible cancellation, reviews, disputes and refund requests |
| Notifications | Unread count in navigation, list, mark read, delete, refresh, and open Orders; refreshes every 30 seconds and on window focus |
| Admin / Shop desk → Shops & branches | Create/edit/delete shops and branches; admin approval/suspension and platform-fee forms |
| Admin / Shop desk → Products & media | Create products, edit/delete an accessible product, open a managed product by ID, create/edit/delete variants, active/default variant settings, image upload/URL, edit image URL/alt text/display order, and remove images |
| Admin → Categories | Existing category management, activation, soft deletion and restoration |
| Admin / Shop desk → GST settings | Product HSN/GST percentage, branch seller GSTIN, delivery SAC/GST percentage, and included-GST pricing |
| Admin / Shop desk → Inventory | Create stock, adjust quantities, configure thresholds and see active low-stock alerts |
| Admin / Shop desk → Delivery | Delivery zones, fees/minimum spend and recurring time-slot management |
| Admin / Shop desk → Shop orders | Shop-scoped line items and prices, delivery branch/date, permitted status transitions, and optional status notes |
| Admin / Shop desk → Team | Search existing accounts by name/email, select the matching name and email, change Staff/Manager roles, and remove memberships; team rows display names/emails and the API checks shop-level permissions |
| Admin / Shop desk → Sales reports | Date-range sales, popular products and current low-stock items; administrators can also select platform totals |
| Shop owner / Admin → Coupons | Create and maintain active coupons in allowed shop scope; percentage is API value 0 and fixed amount is 1 |
| Admin → Users | Existing account listing/edit/deactivation, plus create Customer/ShopOwner/ShopStaff accounts and additional platform administrators |
| Admin → Customer orders | Browse recent orders or search by order number, customer name/email or purchased product name, then view/download/print the invoice and payment details, and confirm cash receipt for eligible delivered COD orders; also accessible directly from Shop orders |
| Admin → Order emails | Recent delivery status, recipient, message, attempts and sent time |
| Admin → Refunds / Disputes / Moderation / Audit | Existing settlement, resolution, review visibility/report moderation and audit search |

JSON responses use the backend `ApiResponse<T>.data` envelope. Invoice downloads use authenticated PDF blobs, with JSON errors still surfaced as readable messages. Parallel requests share one refresh-token rotation, and a failed renewal clears the session across the UI. Protected pages return to sign-in when the session is lost.

The backend remains authoritative for offer eligibility, amounts, stock, capacity, authorization and workflow transitions. Checkout preview reserves nothing. Offer cards show estimated savings; the grand total comes from the preview and is validated again by checkout. A coupon selection is replaced rather than stacked with another coupon.

Configure the existing SMTP settings and `PasswordRecovery:ResetUrl` (for example `https://shop.example.com/reset-password`) for recovery mail. The reset page removes email/token query parameters from the address bar after reading them into memory, and the page sets a no-referrer policy. Reloading after removal requires opening the original email link again or requesting a new link. Password changes end existing sessions and return the customer to sign-in.

Only features exposed by the API are represented. Manual tracking references are now implemented. Automatic external refund execution and carrier integrations remain separate. The first administrator bootstrap remains a deployment task through the documented API, rather than an anonymous storefront control. Browser interaction still needs a local hands-on check; the frontend production build and component rendering checks passed.
## Sign-in required while shopping

A signed-out Add to cart action opens sign-in with a friendly explanation before calling the cart API. The selected variant and quantity are kept for up to 15 minutes in the current tab. A successful login or registration adds the item once and opens Cart. Incorrect credentials keep the selection. Continue browsing, navigating away, or signing out cancels the pending add.

When a session expires, the client first attempts the existing refresh flow. If authentication cannot be renewed, the UI opens sign-in and keeps the intended internal destination. A cart add can resume after login; checkout/payment submission is never replayed automatically. The API continues returning 401 for unauthenticated protected requests.
## Buy now without adding to cart

Choose **Buy now** on a product card, category result, or product detail page. Product details let the customer choose a pack and quantity first. Signed-out customers see a friendly sign-in message and return to direct checkout with the same selection after successful login or registration. Signing in never places the order automatically.

Direct checkout shows only the selected product. Adjust quantity, select an address and delivery branch/date/time, apply an eligible offer, review the server-calculated total, and choose cash on delivery or Razorpay. If an address is missing, use Manage addresses, save one, then Continue direct checkout. The current tab retains the selection for up to 15 minutes.

```mermaid
flowchart LR
    Product[Product: Buy now] --> Auth{Signed in?}
    Auth -->|No| Login[Sign in / register]
    Login --> Checkout[Direct checkout]
    Auth -->|Yes| Checkout
    Checkout --> Review[Quantity, address, delivery, offer and total]
    Review --> Place[Place order]
    Place --> Orders[Payment, order details and invoice]
```

The saved cart is neither read nor changed by direct purchase, including when it already contains the same variant. Prices, public product availability, coupons, branch stock and delivery capacity are checked by the API; preview reserves nothing. The created order uses the same invoice, notification, status, cancellation and payment workflows as cart checkout.

If Razorpay cannot open or its payment window is closed, the saved-order panel offers Continue payment for that existing order and View order. It does not submit checkout again. Closing the checkout page ends this local payment-retry panel; the saved order remains in Orders.

Restart the API after installing these changes, then refresh the frontend. Direct purchase uses existing database objects and requires no additional SQL migration.

## Selecting accounts and orders by name

On Team, select a shop and type at least two characters of a person's name or email. Choose a matching account, confirm its email to distinguish people with the same name, select Staff or Manager, and Add member. The owner and existing members are excluded. Results are limited to 20 matches; narrow the search when necessary. The selected account and existing team rows show names and emails, including during role editing. Search requires the same shop management permission as changing the team.

Customer orders initially shows the 20 most recent orders. Search by order number, purchaser name/email or any purchased product name. Cards show the order number, customer name/email, a product summary, creation date, payment/order statuses and grand total. Choose Open order to see the existing purchase document and payment actions. An order containing multiple products appears once. Clear the search for recent orders or narrow it to find a specific older order. Existing Shop orders links still open the selected customer order directly.

These selections resolve IDs automatically. Existing exact IDs also work in search when available. Empty results, loading states, errors and retry controls are shown; older search responses are ignored. Publish the updated SQL project and restart the API before using these searches.

## Included GST and online payment

Selling prices and delivery fees already include GST. The checkout summary extracts the included GST after coupons and shows the value before GST, CGST, SGST, UTGST when relevant, IGST and total included GST. It does not add GST a second time. Order list cards show the included GST amount; purchase details, browser print/save as PDF and downloaded PDF show the saved tax breakdown, HSN/SAC, seller GSTIN and supply state. Later tax-setting changes do not rewrite an existing bill.

A shop owner, shop manager or platform administrator configures rates in GST settings. Choose a shop, branch and product by name. Product GST also appears when opening a product in Products & media, including products not yet visible in the storefront. Enter verified product HSN and GST rate (zero is supported), the dispatch branch GSTIN, and the delivery SAC/rate where applicable. Customers select their delivery address state/UT by name. A non-zero taxable line requires seller registration and a delivery state. Unconfigured legacy settings remain distinguishable from an explicitly configured zero rate; partial breakdowns are labeled.

Checkout reads payment availability from the API. When Razorpay credentials are absent it disables that option, explains why, and leaves COD available. Credential rejection and provider/network failures produce readable errors. Failed online checkout rolls back its local order, stock, cart and coupon changes. A saved order whose Razorpay popup fails to open can continue payment without submitting a new checkout.

Publish the updated SQL project, restart the API and refresh the frontend. Configure your own Razorpay keys through User Secrets or environment variables to enable online payment. No test files were added for this change.


## December 4 hands-on workflows

| Page / tab | How to use it |
| --- | --- |
| Orders | Search number/product, filter status, use Previous/Next. Continue payment reuses the existing pending Razorpay order. Details & actions includes tracking, return eligibility, refunds and support. |
| Profile → Email and sessions | Request verification, open its link and explicitly confirm. Refresh status. End another sign-in or all other sign-ins; their access and refresh tokens immediately stop working. |
| Shop desk → Setup readiness | Choose a shop to see missing setup. Administrators can choose platform configuration; flags expose no credentials. |
| Shop desk → Shop orders → View items | Enter manual carrier/reference/link/exception details. Record confirmation only after Delivered. |
| Shop desk → Returns | Owner/Manager enables eligible products/window/rules/instructions. Operators approve/reject with notes, then record goods received. Customer refund progress remains a separate outcome. |
| Shop desk → Customer support | Reply to assigned shipment cases. Optional PNG/JPEG/PDF attachments are private. Close/reopen retains history. Admin → Customer orders handles whole-order cases. |
| Inventory | Set branch/item thresholds. Quantity at or below the threshold displays an alert; restocking resolves it. |
| Sales reports | Run scope and UTC range, then export the loaded CSV snapshot. Currency and branch names identify data; formula-leading text is neutralized. |
| Team / Admin orders / catalog | Previous/Next reaches older results. Candidate labels distinguish application roles from Staff/Manager membership. |

Checkout preserves its per-user/per-mode request ID in tab storage until completion. Check previous checkout reads an existing result after a lost response. Retry the same selections with that identity; continue a saved payment from Orders after leaving checkout.

Returns start disabled. A return does not send money, rewrite billed GST or automatically restock goods. Verification does not block shopping. A failed attachment upload leaves the saved reply intact.

Publish the updated SQL project and restart the matching .NET 10 API before using these screens. See [implementation/deployment evidence](../../docs/REQUIREMENTS_IMPLEMENTATION.md). Browser keyboard/mobile checks remain manual acceptance items; build and API checks are recorded separately.
