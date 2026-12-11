# FreshCart requirements and improvement roadmap

## Purpose

FreshCart connects customers with nearby shops selling fresh produce and other local goods. This document describes the current documented product scope, the main workflows, and a prioritized set of improvements. It is a product requirements guide; items marked **Proposed** are not claims that the feature is already implemented.

## Product goals

1. Help customers find products and shops quickly, with useful availability information.
2. Make checkout totals, delivery choices, payment state, and order progress easy to understand.
3. Give shop teams practical tools for keeping catalog, stock, delivery capacity, and orders current.
4. Give administrators the controls and records needed to operate a multi-shop marketplace.
5. Protect customer accounts, payment flow, personal information, and business records.

## People and permissions

| Person | Main needs | Access boundary |
| --- | --- | --- |
| Customer | Find products, manage addresses/cart, purchase, track orders, request help | Own account, addresses, cart, orders, saved lists and support cases |
| Shop owner | Set up shop, catalog, branches, delivery, staff, offers and orders | Shops and branches they own or are authorized to manage |
| Shop manager/staff | Fulfil orders, update stock and delivery progress, answer support | Shop-scoped tasks granted by the owner/admin |
| Platform administrator | Manage marketplace accounts, shops, operations, reporting and escalations | Platform-wide functions, with sensitive actions recorded |

## Current documented capabilities

The frontend page guide at `../frontend/docs/UI_PAGES.md` documents these existing workflows. Confirm them against the running application before treating them as release acceptance evidence.

### Priority 0 implementation status

- **P0.1 Search synchronization — implemented.** The header and catalog search now share application-level state. Editing either search updates the other; search-result routes update live without adding one browser-history entry per typed character. Browser back/forward restores the route query. Opening a shop's product list starts with a blank catalog search.
- **P0.2 Stock and delivery capacity — already enforced by the API.** Checkout preview checks branch inventory and slot availability. Final checkout repeats those checks in a serializable transaction, applies inventory movements, and rejects a changed/full slot. These checks remain server authoritative.
- **P0.3 Checkout reliability — already implemented.** The API claims a persisted checkout request identity and rejects changed/replayed requests safely. Checkout can query a prior request and resume payment for its saved order. Checkout UI-handled errors suppress the duplicate global toast.
- **P0.4 Order status messages — implemented.** Status history exposes who changed a status, when, and an optional customer-safe note. Internal shop notes are stored separately and excluded from customer notifications. Order emails have automatic retries and an administrator-only manual retry action with retry audit metadata.
- **P1.1 Substitutions — price-changing approval and purchase-invoice revisions implemented.** Proposals show quantity, included GST and the revised grand total. Approval rechecks the price, tax and total and atomically changes stock, current order items, totals and an immutable numbered invoice revision. Original and previous invoice PDFs are downloadable from invoice history. Original monetary line discounts are retained and capped at the new line value. Unpaid COD collection amounts are revised; cheaper paid purchases create a pending refund request; dearer paid purchases show an outstanding balance collected externally and recorded with an administrator receipt. Unpaid Razorpay orders must be paid before adjustment, and pending refund settlements block new adjustments. Automatic supplementary gateway charges and statutory e-invoice/credit-note integration are not implemented. A refund exceeding the original payment's remaining refundable balance is rejected; supplementary receipts require external reconciliation in that case. See `ORDER_ADJUSTMENTS.md` for deployment and operation details.
- **P1.2 Variable weight and quality reports — implemented with explicit customer approval and separate financial settlement.** Shop teams propose actual packed quantities for kg/g items; customers approve the exact revised quantity and total. Structured delivered-item reports cover damage, poor quality/spoilage, short delivery and wrong items, with affected quantities and optional private JPEG/PNG/PDF evidence. Authorized shop teams or administrators record resolved, declined or escalated outcomes with customer-visible explanations. Conversations retain review/close/reopen history and evidence. Reporting or reviewing a complaint does not itself issue a refund, send a replacement or restock food; those retain their existing explicit workflows. One approved weight adjustment per order line is supported. See `QUALITY_AND_BASKET_REMINDERS.md`.
- **P1.3 Product freshness and handling details — implemented.** Sellers can optionally enter origin, season, grade/size, packed date, storage guidance and certification claim/reference. Values are displayed on product details and copied to order items at checkout, so order history retains the facts supplied at purchase time. Certification is labeled seller-provided and explicitly not independently verified by FreshCart. Fields remain optional.
- **P1.4 Delivery instructions — implemented.** Customers can save an optional handoff note with an address. Checkout snapshots it onto each shop shipment, where it is returned only by the authorized shop-order endpoint. Customer order details and printable summaries show the saved note; editing the address later does not change prior shipment notes.
- **P2.1 Repeat purchases and reminder drafts — implemented.** Reorder and named saved baskets retain quantities and saved packs. Unavailable saved products remain visible and are skipped rather than silently replaced; normal checkout rechecks prices, stock and eligibility. Optional reminders appear in Saved items on the chosen date, with a one-time or 1–365 day recurrence advanced only after acknowledgement. Owners can edit/disable them; repeated acknowledgement of the same date cannot advance twice. These are in-app reminder drafts, not background email/push notifications or automatic purchases.
- **P2.2 Saved products, alerts and suggestions — implemented for in-app notifications.** Customers explicitly opt into per-pack restock/price-drop alerts, optionally set a target price, and edit/remove individual preferences or delete all alert preferences from Saved items. A bounded background worker observes public catalog/active-branch stock, atomically queues product-linked bell notifications with its observation updates, and throttles notifications per pack. Price alerts pause when the currency changes until preferences are reviewed. Optional suggestions use the customer's recent order categories only after explicit opt-in and return public stocked products. Suggestion preferences can be disabled or physically deleted; no separate browsing profile or derived recommendation cache is stored. Order records and already delivered notifications have their existing independent lifecycle. Alert emails/push delivery are not implemented. See `PRODUCT_ALERTS_AND_SUGGESTIONS.md`.
- **P3.1 Shop readiness — implemented as a setup checklist.** The API computes shop-scoped readiness checks and the UI links the missing setup actions. Readiness remains advisory; it does not automatically block every order.
- **P3.2 Operational reporting — partially implemented.** Shop/platform sales, popular products and low-stock reports with CSV exports are available. Cancellation, fulfillment, substitution, refund, support-response and slot-utilization metrics remain follow-up work.
- **P3.3 Integrations — manual tracking supported.** Shop staff can maintain shipment tracking manually. An external carrier adapter remains unselected and is not configured.

- Browse and search products; filter by category, price and availability; open product details; add to cart or buy directly.
- Browse local shops and category results.
- Register/sign in, request a password reset, manage profile/security, verify email when configured, and manage sign-in sessions.
- Manage delivery addresses and choose an address during checkout.
- Create and manage wishlists.
- Cart and direct purchase checkout, including branch/date/time selection, coupon/offer selection, server-generated checkout previews, COD and Razorpay where configured.
- Orders, invoices/PDF/print, permitted cancellation, reorder, shipment tracking references, status timeline, returns/refunds/disputes, reviews and customer support.
- Notifications for order events, including unread state.
- Shop/admin management for shops, branches, team, products, media, variants, GST, stock, delivery zones/time windows, coupons, shop orders and reports.
- Platform account, moderation, audit, refund/dispute and order-email operations.

## Primary user journeys

### Discover and purchase

1. A customer searches or selects a category/shop.
2. The product page shows price, unit/pack, images, description, and available stock/branch information where supplied.
3. The customer selects a pack and quantity, then adds to cart or chooses Buy now.
4. Checkout validates address coverage, branch service, delivery date/slot capacity, stock and eligible offers.
5. The customer reviews item value, discount, delivery fee, included GST breakdown and grand total, then selects an available payment method.
6. The API revalidates the order before creating it. The confirmation screen and notification provide a clear order reference and next action.

### Fulfil and deliver

1. A shop operator sees a new order in the shop queue.
2. The operator accepts/prepares it or records a permitted exception.
3. Status updates create an order timeline entry and customer notification/email when configured.
4. The operator records delivery/tracking milestones and confirms completion.
5. The customer can view progress, contact support, or request cancellation/return/refund when the relevant policy and order status allow it.

### Maintain the shop

1. The owner configures shop details, branches, staff and service areas.
2. The team publishes products, packs/prices, media, tax settings and inventory.
3. The team defines delivery time windows/capacity, minimum order values, delivery charges, coupons and return policy.
4. Readiness information identifies missing setup and blocks misleading availability or checkout where required configuration is absent.

## Proposed improvements

### Priority 0 — Reliability and clarity

#### P0.1 A single source of truth for search

**Problem:** The header search and catalog search can appear to show the same query while holding separate state.

**Requirement:** Search terms and filters must be synchronized through one catalog state or URL query parameters. Clearing either visible search control clears the active search. Browser back/forward restores the query and filters. Search suggestions do not change the active results until chosen or submitted.

**Acceptance:** A query entered in the header is reflected in catalog results. Clearing the header clears catalog results and the local input; clearing the catalog input updates the header. Refresh and browser navigation preserve the expected state.

#### P0.2 Honest stock and delivery availability

**Requirement:** Show which branch can fulfil an item for the selected address, the available quantity where safe, and whether a requested quantity/slot is unavailable. Recheck stock and slot capacity on quote and final order submission. Handle competing purchases without overselling.

**Acceptance:** Checkout never claims an order is confirmed from a stale preview. If stock/capacity changes, the customer receives a specific explanation and can change quantity, branch, date or slot without losing the rest of the checkout.

#### P0.3 Clear checkout and payment outcomes

**Requirement:** Show each checkout validation or API error once, beside the relevant summary/form or in one global notification according to the error type. Distinguish order creation from payment completion. Provide a safe way to resume/check an uncertain payment without creating a second order.

**Acceptance:** A failed quote is explained once. The final order reference is shown only after order creation. Razorpay pending/failed/success states are explicit and refresh-safe. Repeated submission with the same request identity does not create duplicate orders.

#### P0.4 Customer-ready order messages

**Requirement:** Every visible status has a plain-language description and an explanatory next step. Status history records who changed it, when, and an optional customer-safe note. Email delivery failure is visible to operators and can be retried without repeating the status change.

**Acceptance:** The customer order page and notifications agree on current status. Operators can see whether a status email was sent or needs retry. No internal-only notes are sent to customers.

### Priority 1 — Fresh-produce marketplace workflows

#### P1.1 Substitution preferences for unavailable produce

**Requirement:** Before checkout, customers can choose per item: no substitution, contact me, or allow a similar item up to a maximum price. Shop operators can propose an alternative with product, quantity and price; customers approve/decline before fulfilment or under an explicitly configured rule.

**Acceptance:** An unapproved substitute is never charged as if it were the original item. Changes update the order total and tax snapshot and are recorded in order history. Customers receive an in-app notification and email when a decision is needed.

#### P1.2 Produce quality and weighing adjustments

**Requirement:** For variable-weight goods, support estimated quantity/price at checkout and the actual packed weight/price at fulfilment, with a configurable upper price limit and customer consent. Record rejected/damaged/short items with reason and optional private evidence.

**Acceptance:** The final charged amount cannot exceed the customer-approved limit. The order shows estimate versus final value and adjustment reason. Any refund or capture adjustment follows the configured payment provider capability and is never implied to have happened until confirmed.

#### P1.3 Product freshness and handling details

**Requirement:** Let shops maintain structured product facts where relevant: origin, season, grade/size, harvested/packed date, storage guidance, and organic certification claim/reference. Display only verified/configured fields and show when a detail is seller-provided.

**Acceptance:** Product facts are optional by category, validated by field type, visible on product detail and order snapshot where appropriate, and do not present unverified certification as platform-certified.

#### P1.4 Delivery instructions and handoff preferences

**Requirement:** Customers can save optional delivery instructions per address and optionally specify a handoff preference. Shop operators see these only for orders they fulfil; instructions are not exposed in public listings or analytics exports.

**Acceptance:** Instructions are shown during fulfilment and retained with the order snapshot, with access controlled by order/shop authorization.

### Priority 2 — Customer retention and convenience

#### P2.1 Buy-again and recurring baskets

**Requirement:** Customers can rebuild a cart from a previous order and save a named basket for repeat purchases. A recurring basket is a reminder or draft by default; it must not place or charge an order without explicit customer confirmation.

**Acceptance:** Unavailable items are marked and can be removed/replaced. Current prices, stock, coupons, delivery fees and tax are recalculated through the normal checkout quote.

#### P2.2 Saved products, price/stock alerts and recommendations

**Requirement:** Customers can opt in to alerts for restocked products and price changes. Recommendations may use category and purchase history only with clear privacy controls and a way to disable personalization.

**Acceptance:** Alert preferences are configurable and deletable. Recommendations never bypass availability, eligibility, or shop boundaries and are labeled as suggestions.

#### P2.3 Loyalty and promotions

**Implemented:** [Loyalty and rewards](LOYALTY_AND_REWARDS.md) documents seller opt-in, earning, the wallet, checkout discounts, invoice presentation, cancellation/refund reversals and recovery. Initial policy: no coupon stacking, INR only, no expiry, whole-point redemption capped at 10% of items. Database publication and live release checks remain required.

**Requirement:** Provide a transparent points/rewards ledger and promotion rules only after coupon stacking, refund reversals and accounting behavior are defined. Display eligible savings before final confirmation.

**Acceptance:** Points earned, redeemed, expired and reversed are auditable. The API is authoritative for eligibility and total; refund/cancel flows reverse rewards consistently.

### Priority 3 — Shop operations and platform scale

#### P3.1 Shop readiness checklist

**Requirement:** Show owners a guided checklist for profile approval, branch address, service area, slots/capacity, products/variants, inventory, tax, payment and return policy. Link each missing item directly to its setup page.

**Acceptance:** Readiness is computed from persisted settings by the API. Checkout blocks only on configuration that is actually required for the selected order and gives an actionable message.

#### P3.2 Operational reporting and exports

**Implemented with explicit data boundaries:** [Operational reporting](OPERATIONAL_REPORTING.md) adds scoped operational metrics, currency-separated money, current stockouts, slot reference usage and audited server-side CSV exports. Current stock/capacity snapshots are explicitly labeled; historical stockout duration and capacity/closure history require future event capture. Database publication and live release checks remain required.

**Requirement:** Provide scoped reports for sales, cancellations, fulfilment time, stockouts, substitutions, refunds, support response time and delivery-slot utilization. Allow role-appropriate CSV exports with safe handling of spreadsheet formulas and personal data minimization.

**Acceptance:** Report totals reconcile to order/payment records, date/time zone is explicit, and each export is permission checked and audited.

#### P3.3 Integration boundaries

**Requirement:** Add a carrier or payment/refund provider integration only after selecting the provider, defining credentials/secrets handling, webhook authentication, retry/idempotency and reconciliation. Keep manual tracking as a supported fallback.

**Acceptance:** Provider webhooks are signature-checked, idempotent and observable. Failed integration events can be replayed safely; manual shop operations remain available during provider outages.

## Cross-cutting requirements

### API and architecture

- The API is authoritative for identity, permissions, stock, slot capacity, prices, coupon eligibility, GST, order state, refund state and totals. The browser may preview but may not decide a final amount.
- Keep the established layering: API controller → service/business rules → repository interface → repository/data layer. Controllers handle HTTP binding/authorization and return the standard response envelope; business rules stay in services.
- Use request/response model classes with get/set properties in the existing style. Validate inputs at the API boundary and enforce invariants again in business logic.
- Use database transactions for order, stock, coupon, payment and refund state transitions that must succeed together. Use idempotency keys for checkout/payment/webhook operations.
- Apply role and resource-level authorization in the API, not only by hiding UI controls. Scope shop data to the selected authorized shop.
- Record auditable events for sensitive administrative changes and state transitions. Do not log passwords, tokens, SMTP credentials, full payment secrets or unnecessary personal data.

### User experience and accessibility

- Use the shared FreshCart field, button, table, dialog, toast and card components. Keep button sizes, error placement, loading/empty states and action patterns consistent.
- Use separate detail/edit/action pages for workflows that need context; use dialogs for small, focused confirmations or edits.
- Support keyboard navigation, visible focus, semantic labels, status announcements and responsive layouts.
- Give each API error one clear home. Preserve valid form state after recoverable failures and describe how the customer can proceed.

### Privacy and security

- Minimize retained customer data and define retention/deletion rules for profile pictures, addresses, support attachments, order documents and audit records.
- Store secrets in development secrets or deployment secret storage, never in committed configuration or frontend environment variables.
- Restrict private uploads by type/size, scan where deployment supports it, and serve attachments only after authorization.
- Rate-limit authentication, email, search and support endpoints where abuse could affect account security or availability.

### Operations and reliability

- Add structured logs and metrics for checkout failures, payment reconciliation, email delivery, stock conflicts, failed uploads and background jobs, using correlation IDs.
- Provide health/readiness checks and deployment guidance for database migrations, email/payment configuration, backup and restore.
- Define backup and restore procedures and test restoration before production launch.
- Make background notifications/email retryable, idempotent and observable; a mail outage must not silently undo a valid order.

## Recommended delivery plan

1. **First:** Verify and finish P0 search synchronization, stock/slot race handling, single-place checkout errors, payment recovery, and customer-facing order status/email consistency.
2. **Next:** Add substitution preferences and variable-weight adjustment as a complete order workflow, including API, database snapshot, UI, notifications and settlement rules.
3. **Then:** Add buy-again and saved baskets. Product provenance/freshness facts and delivery instructions are now implemented.
4. **Implemented next:** Loyalty and scoped operational reporting are implemented as described above.
5. **Provider-dependent next step (P3.3):** Keep manual shipment/refund operations available. Automatic carrier/refund connectors require a selected provider, its account credentials, webhook contract and reconciliation rules; no provider integration is claimed by this change.

## Release acceptance checklist

- Each customer flow works signed in and signed out where intended, including cancellation and recovery paths.
- API authorization is verified for customer, shop staff/manager/owner and platform administrator scopes.
- Totals, included GST, discount, delivery fees, payment status and invoice snapshot agree across checkout, order details and PDF.
- Inventory, capacity, coupon usage, payment and order transitions remain correct under retries and concurrent requests.
- Empty, loading, validation, conflict, network-error and success states are clear and not duplicated.
- Desktop and mobile layouts, keyboard navigation, screen-reader labels and focus handling are reviewed.
- Database migration, configuration, backup/restore, email/payment provider behavior and operational logs are documented.

## Decisions to make before implementing provider-dependent items

- Which carrier(s), if any, should provide automatic shipment tracking?
- Should a substitution require customer approval in every case, or can customers opt into price-limited automatic substitutions?
- Which items are sold by exact weight versus fixed pack, and what maximum price variance can customers approve?
- Loyalty funding is now defined: explicit shop opt-in and seller-funded invoice discounts. Any platform-funded program needs a separate accounting policy.
- What privacy/retention period applies to uploaded support evidence and delivery instructions?


## Architecture migration priority — 11 December 2026

Before another product feature, complete the repository-wide contract and persistence migration described in [coding standards](CODING_STANDARDS.md). Formatting, class/file separation, validation resources, service key generation and Identity source/schema renaming have been applied. Remaining work is tracked explicitly: per-operation requests and entity/DTO/response mapping in other domains, legacy write/read procedure separation with transaction preservation, and persisted editable lookup APIs/seeds. The Identity rename scripts are prepared but not executed.
