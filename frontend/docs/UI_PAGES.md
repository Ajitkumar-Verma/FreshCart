# FreshCart UI pages

The frontend uses reusable fields and buttons from `src/components/ui`, feature API clients under `src/apis`, and hash routes in `src/constants/routes.js`. It connects to `VITE_API_BASE_URL`, defaulting to `http://localhost:5089`.

| Screen / entry point | Connected functionality |
| --- | --- |
| Shop and category results | Search, category/price/availability filters, add items, and open product details |
| Product details | Description, image gallery, pack/variant selection, prices, add to cart, save to a wishlist, published reviews, report a review, and delete an owned review |
| Local shops | Approved shop information |
| Sign in / Create account | Authentication and registration with validation and loading/error feedback |
| Forgot password | Generic reset-email confirmation from the API |
| Reset password | Email-link token submission, new-password confirmation, expiry/error feedback, and sign-in after success |
| Profile | Edit contact details, read the account ID used for team invitations, change password, and sign out |
| Addresses | Create, edit, delete, and select a default delivery address |
| Wishlists | Create, rename and delete lists; save/remove products, view products, and add saved products to the cart |
| Cart | Quantity changes, delivery address/date/branch/time selection, eligible coupon cards, manual coupon entry, coupon removal, authoritative checkout preview, cash on delivery and Razorpay checkout |
| Orders → Details & actions | Historical purchaser/address/shop/item details, per-shop totals and discounts, payment/refund/balance amounts, status timeline, invoice PDF download, print/save as PDF, reorder, eligible cancellation, reviews, disputes and refund requests |
| Notifications | Unread count in navigation, list, mark read, delete, refresh, and open Orders; refreshes every 30 seconds and on window focus |
| Admin / Shop desk → Shops & branches | Create/edit/delete shops and branches; admin approval/suspension and platform-fee forms |
| Admin / Shop desk → Products & media | Create products, edit/delete an accessible product, open a managed product by ID, create/edit/delete variants, active/default variant settings, image upload/URL, edit image URL/alt text/display order, and remove images |
| Admin → Categories | Existing category management, activation, soft deletion and restoration |
| Admin / Shop desk → Inventory | Create branch/variant stock rows and record quantity adjustments |
| Admin / Shop desk → Delivery | Delivery zones, fees/minimum spend and recurring time-slot management |
| Admin / Shop desk → Shop orders | Shop-scoped line items and prices, delivery branch/date, permitted status transitions, and optional status notes |
| Admin / Shop desk → Team | Add existing accounts by ID, change Staff/Manager roles, and remove memberships; the API checks shop-level permissions |
| Admin / Shop desk → Sales reports | Date-range sales, popular products and current low-stock items; administrators can also select platform totals |
| Shop owner / Admin → Coupons | Create and maintain active coupons in allowed shop scope; percentage is API value 0 and fixed amount is 1 |
| Admin → Users | Existing account listing/edit/deactivation, plus create Customer/ShopOwner/ShopStaff accounts and additional platform administrators |
| Admin → Customer orders | Open a customer order by ID, view/download/print the invoice and payment details, and confirm cash receipt for eligible delivered COD orders; also accessible directly from Shop orders |
| Admin → Order emails | Recent delivery status, recipient, message, attempts and sent time |
| Admin → Refunds / Disputes / Moderation / Audit | Existing settlement, resolution, review visibility/report moderation and audit search |

JSON responses use the backend `ApiResponse<T>.data` envelope. Invoice downloads use authenticated PDF blobs, with JSON errors still surfaced as readable messages. Parallel requests share one refresh-token rotation, and a failed renewal clears the session across the UI. Protected pages return to sign-in when the session is lost.

The backend remains authoritative for offer eligibility, amounts, stock, capacity, authorization and workflow transitions. Checkout preview reserves nothing. Offer cards show estimated savings; the grand total comes from the preview and is validated again by checkout. A coupon selection is replaced rather than stacked with another coupon.

Configure the existing SMTP settings and `PasswordRecovery:ResetUrl` (for example `https://shop.example.com/reset-password`) for recovery mail. The reset page removes email/token query parameters from the address bar after reading them into memory, and the page sets a no-referrer policy. Reloading after removal requires opening the original email link again or requesting a new link. Password changes end existing sessions and return the customer to sign-in.

Only features exposed by the API are represented. Tracking numbers, tax configuration, automatic external refund execution, and other unimplemented backend features are not simulated. The first administrator bootstrap remains a deployment task through the documented API, rather than an anonymous storefront control. Browser interaction still needs a local hands-on check; the frontend production build and component rendering checks passed.
## Sign-in required while shopping

A signed-out Add to cart action opens sign-in with a friendly explanation before calling the cart API. The selected variant and quantity are kept for up to 15 minutes in the current tab. A successful login or registration adds the item once and opens Cart. Incorrect credentials keep the selection. Continue browsing, navigating away, or signing out cancels the pending add.

When a session expires, the client first attempts the existing refresh flow. If authentication cannot be renewed, the UI opens sign-in and keeps the intended internal destination. A cart add can resume after login; checkout/payment submission is never replayed automatically. The API continues returning 401 for unauthenticated protected requests.