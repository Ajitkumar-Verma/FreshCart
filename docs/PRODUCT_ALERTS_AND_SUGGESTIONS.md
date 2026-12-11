# Product alerts and optional shopping suggestions

## Customer workflow

1. Open a product and choose its pack. Stock and price alerts opens a focused dialog. Signing in is required to save preferences.
2. Select restock alerts, price drops, or both. A blank target means future price drops; a new target price must be below the current pack price. A target alert requires a downward crossing from above the target to at or below it.
3. Saving establishes the current price/availability baseline. An already available product does not immediately produce a restock alert. Price changes before subscription are not retroactively notified.
4. Updates appear in the existing notification bell and Notifications page, with the same unread/read behavior as order updates. View product opens the product's details and available packs. Alerts do not add anything to the cart or submit checkout.
5. Saved items → Your product alerts lists subscriptions by product and pack. Edit preferences, remove one, or remove all. Both checkboxes off also removes the subscription. Removing a wishlist does not remove these separate opt-in preferences.

There are at most 100 subscribed packs per customer. Unavailable/unlisted packs remain manageable for removal. Alerts are in-app only; no stock/price email or push channel is enabled by this implementation.

## Stock, price and delivery meaning

Stock availability means positive stock in at least one active branch of an approved shop for a public product/category/pack. It is not a delivery quote for the customer's address or a stock reservation. The checkout API still checks the selected address, branch, quantity and delivery capacity.

Prices are catalog pack prices, not coupon-adjusted checkout totals. Alerts compare prices in the subscribed currency. If a merchant changes currency, price alerts pause; Saved items shows the paused state and editing/saving preferences establishes a new explicit baseline. Stock alerts continue to use availability.

The worker wakes every 60 seconds and processes up to 100 due subscriptions per batch. Each checked subscription becomes eligible again after five minutes. These are polling intervals, not a guaranteed delivery deadline; load/outages can delay checks and transient changes between checks can be missed.

At most one combined stock/price notification per subscription is created in 24 hours. During the cooldown, a qualifying state remains deferred while it is still true; a transient condition that disappears before another eligible check is not notified later as current availability. A service transaction locks the due subscription and commits notification insertion with its new baseline/check time, so a failed or interrupted transaction can retry without a partial notification/baseline write. Multiple application instances serialize these checks through database locks.

Removing preferences prevents subsequent checks. Previously delivered notifications remain separately removable from Notifications. No payment credentials or email-provider configuration are used by this alert channel.

## Optional suggestions and privacy

Saved items → Shopping suggestions defaults to off. Enable suggestions explicitly permits category-based suggestions from the customer's recent non-cancelled orders. The API returns at most eight products with active public catalog/category/shop/pack state and stock in an active branch. Each card shows its shop. Suggestions are labeled and use normal product/cart/checkout operations.

Turn suggestions off saves the disabled preference. Clear suggestion preference physically removes that preference and returns to the disabled default. No browsing events, derived customer profile, or persisted recommendation results are added by this feature. Original order records remain available in Orders; deleting this preference does not delete purchase documents. Subscription deletion and recommendation-preference deletion are separate controls.

Without opt-in the service returns an empty suggestion list, and the database candidate query also checks opt-in. Query scope is derived from the authenticated customer, not a user ID in request JSON. Clearing/disabling suggestions invalidates pending UI requests and clears displayed suggestions.

## API

All routes require authentication and use the standard API response envelope.

| Method/path | Behavior |
| --- | --- |
| GET /api/product-alerts | Own subscriptions with current state and currency pause indicator |
| PUT /api/product-alerts/{variantId} | Set stockAlert, priceAlert and optional targetPrice; both flags false removes the owned preference |
| DELETE /api/product-alerts/{variantId} | Remove one owned preference, including an unlisted pack |
| DELETE /api/product-alerts | Delete all owned alert preferences |
| GET /api/shopping-preferences | Own recommendationsEnabled value; false by default |
| PUT /api/shopping-preferences | Explicit recommendationsEnabled opt-in/out |
| DELETE /api/shopping-preferences | Delete the recommendation preference |
| GET /api/shopping-preferences/suggestions | At most eight public available products for the opted-in customer |

Invalid target data returns 400, missing authentication 401, non-public/nonexistent pack subscriptions 404, and the subscription cap 409. Deletes are ownership-scoped and idempotent. No route accepts another customer's identity as an authorization scope.

## Deployment and acceptance

Publish FreshCart.Database before restarting the API. The SSDT project includes ProductAlerts, ShoppingPreferences, ProductAlertState, new procedures and the nullable product link on Notifications. Existing order notifications keep a null product link and retain their order navigation. Database readiness checks include the new alert/preference objects and columns.

The API registers the scoped services/repositories and ProductAlertWorker. Database state and observation timestamps survive restarts; worker failures are logged and later polls retry. UI cards and recommendation controls use shared components.

Build validation does not validate a deployed database. After publishing, check with disposable data: foreign-user isolation; explicit opt-in; out-of-stock to available; any-price drop; target crossing; unchanged price; inactive product/category/shop/branch; currency changes; cooldown/deferred state; duplicate worker execution; worker rollback; removing one/all preferences; read/unread product navigation; disabled/cleared recommendation preferences; no order history; public/stock eligibility; normal cart and checkout revalidation. No test files are added by this implementation.
