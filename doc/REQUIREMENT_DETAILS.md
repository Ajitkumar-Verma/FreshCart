# FreshCart Requirement Details

The single place for what FreshCart must do. Update the business objective, functional requirements or business conditions here when scope or rules change, in the same change as the code. Status: **Implemented**, **Configuration required** (needs deployment settings), **Partial**, **Proposed**. Source status is not deployment readiness: payments, email and the database need their own configuration.

## Business objective

FreshCart is a multi-shop marketplace for fresh produce and local goods. Customers buy from one or more local shops in one checkout; each shop manages its own catalog, stock, delivery coverage and fulfilment; the platform administrator approves shops and operates the marketplace.

1. Help customers find products and shops quickly, with honest availability.
2. Make totals, delivery choices, payment state and order progress clear.
3. Give shop teams practical tools for catalog, stock, delivery capacity and orders.
4. Give administrators the controls and records to operate a multi-shop marketplace.
5. Protect accounts, payment flow, personal information and business records.

## People and permissions

| Person | Role | Access boundary |
| --- | --- | --- |
| Visitor | none | Browse products, categories, shops; sign-in is asked for cart, buy and account actions |
| Customer | `Customer` | Own profile, addresses, wishlists, cart, orders, notifications, loyalty wallet, support cases |
| Shop owner | `ShopOwner` | Shops and branches they own; team, catalog, stock, delivery, coupons, orders, reports, loyalty |
| Shop staff | `ShopStaff` | Shop-scoped tasks of shops where they have an active membership |
| Shop membership roles | `Staff`, `Manager` | Manager may also manage the team and GST settings; membership roles are separate from application roles |
| Platform administrator | `PlatformAdmin` | Accounts, categories, shop approval, platform reports, customer-order lookup, COD receipts, refunds, disputes, moderation, audit |

## Functional requirements

| Id | Requirement | Status |
| --- | --- | --- |
| FR01 | Registration, sign-in with email and password, refresh with rotation, sign-out, change, forgot and reset password with expiring links, email verification, owned sessions that can be ended | Implemented; SMTP and trusted URLs required |
| FR02 | Customer profile with contact details, profile picture, saved addresses with state or UT for GST, delivery instructions and a default address | Implemented |
| FR03 | Public catalog: search and filter by category, shop, price and availability; product details with packs, images, reviews, GST information | Implemented |
| FR04 | Cart and wishlists: quantities, saved lists, reorder, optional reminders, product restock and price-drop alerts, optional suggestions | Implemented |
| FR05 | Checkout for cart and Buy now: address, per-shop branch, date and slot, one coupon or loyalty points, server quote, payment choice; idempotent request identity; stock and slot rechecked at purchase | Implemented |
| FR06 | One customer order with one shop order per participating shop; separate fulfilment and status history with customer-safe notes | Implemented |
| FR07 | Payments: cash on delivery (receipt confirmed by an administrator) and Razorpay with signature verification, webhook events, reconciliation and payment resume | Implemented; Razorpay keys required |
| FR08 | Purchase documents: invoice with GST breakdown, PDF, numbered revisions, invoice history. The PDF is an A4 invoice titled "Tax invoice" when a seller GSTIN was recorded and "Invoice" otherwise (tax data is never invented): brand header, invoice, order, date, status and payment facts, Billed to and Delivered to blocks, one section per shop (seller, dispatch branch, GSTIN and state when recorded, delivery slot), a line table with HSN/SAC, quantity, rate, discount, taxable value, GST rate and amount, GST total per line, a GST summary per rate (CGST and SGST or UTGST, or IGST), payment details, order summary with grand total, GST included and the amount in words, notes for cancelled, refunded and revised orders, and a footer with generation time and page X of Y. Amounts come from the stored snapshot. The invoice page shows the same document with a sticky Download PDF, Print and Back bar, a loading skeleton, an error state with retry, phone cards, dark theme and a clean print layout | Implemented |
| FR09 | Substitution proposals and actual packed weights with customer approval, revised invoices, refunds or balance receipts | Implemented |
| FR10 | Cancellation, refunds (recorded settlements), returns under a shop return policy, disputes, quality reports with private evidence | Implemented |
| FR11 | Shipment tracking maintained by the shop; order timeline; notifications and queued order emails with retries | Implemented |
| FR12 | Reviews of purchased items, review reports and moderation | Implemented |
| FR13 | Order support cases with messages, attachments, close and reopen | Implemented |
| FR14 | Loyalty: shop participation, earn after delivery, redeem at checkout, append-only ledger | Implemented |
| FR15 | Shop setup: shops and branches, approval or suspension, platform fee, team memberships, readiness checklist | Implemented |
| FR16 | Catalog management: products, variants, images, product freshness details, categories (administrator) | Implemented |
| FR17 | Inventory: branch stock, adjustments, reorder levels, low-stock alerts | Implemented |
| FR18 | Delivery configuration: zones by postal code, fees and minimum spend, recurring time slots with capacity | Implemented |
| FR19 | GST: product HSN and rate, branch seller GSTIN and delivery SAC, prices inclusive of GST | Implemented |
| FR20 | Coupons with scope, validity and usage limits; available offers shown at checkout | Implemented |
| FR21 | Reports: shop and platform sales, popular products, low stock, operations and slot utilisation, CSV export (returned as a Base64 JSON file) | Implemented |
| FR22 | Administration: users, platform administrators, order emails, audit log search | Implemented |
| FR23 | Web client with one job per page (management as a sidebar layout with one screen per feature), modals for add, edit, delete and details, responsive and themed, English, French, Hindi and Marathi (language switch in the header; Devanagari renders with system fonts) | Partial; browser verification at all widths, server paging of management lists and some forms are open, see [implementation plan](IMPLEMENTATION_PLAN.md) |
| FR24 | Fresh database from the database project with reference seeds and optional dummy demo data | Implemented; demo data verification open |

## Business conditions

- Money amounts include GST; the server calculates totals, tax, delivery fee and discounts, and the final checkout repeats every check the preview made.
- A customer reaches only their own data; a shop team reaches only the shops where they own or hold an active membership; internal shop notes never reach customers.
- Order items snapshot price, tax and delivery details at purchase; later catalog changes do not alter them.
- Refund amounts cannot exceed what remains refundable on the original payment; refund money is paid outside the system and recorded here.
- Loyalty points are earned only after payment and delivery of every shipment, cannot be combined with a coupon, and are an append-only ledger.
- Deletion is soft; financial history, audit logs and the loyalty ledger are never deleted.
- Cash-on-delivery receipt is confirmed by an administrator; Razorpay orders are confirmed by verified signature or webhook.
- Lists that can grow are paged, searched and sorted on the server: `page`, `pageSize` (1 to 100, 20 by default), `query`, an allowed `sort` and `direction` plus the list's own filters; the answer carries `items`, `page`, `pageSize`, `hasMore` and `totalCount`. An unknown sort, direction or page size is refused with a `400`. Acceptance: the administrator user list (`api/users/page`) finds by name, email or phone, filters by role, sorts by name, email, phone or role, shows "x-y of N" with page-size and page controls, and answers the same rows as the unpaged list for the same filters. The order and fulfillment lists follow the same contract: shop orders and shop returns and support cases filter by status for the shops the signed-in user manages (never another shop's rows), the customer's orders also filter by `from` and `to` dates, and the refund, dispute and order email queues are limited to administrators. The catalog and inventory lists follow it too: managed products (filter by shop, scoped to the shops the user owns or belongs to), management categories (administrators), shop inventory (filter low stock; shop managers only), product reviews (public, newest or by rating, with the review count and average from a summary call) and the pending review reports (administrators).
- Time is stored in UTC; reports state their date boundaries.

## Engineering requirements

| Id | Requirement |
| --- | --- |
| ENG01 | The code follows the [development guide](README.md) and the [mandatory rules](AI_RULES.md); gaps are listed in the [migration plan](MIGRATION_PLAN.md). |
| ENG02 | A fresh database builds from `FreshCart.Database`; a source build never publishes a database or runs a data migration. |
| ENG03 | Secrets and connection strings stay in user secrets, environment variables or a secret store. |
| ENG04 | Every API message is localized in English and French; every web client string is a translation key in all four client languages (`en`, `fr`, `hi`, `mr`). The API localizes `en` and `fr`; `hi` and `mr` requests fall back to English (see the [migration plan](MIGRATION_PLAN.md)). |
| ENG05 | The web client works on phones, tablets and laptops, in light and dark themes, with 44 px touch targets and no horizontal scroll at 360 px. |
| ENG06 | Files use CRLF line endings. |
| ENG07 | Each service method opens its own unit of work and passes it to stateless repositories; services return DTOs and controllers never reference entities; there are no cancellation tokens outside the workers, the readiness check and the Razorpay timeouts. `tools/Test-CodingStandards.ps1` enforces this. |
| ENG08 | Files (PDF, images, CSV exports and other attachments) are exchanged as JSON with `fileName`, `contentType` and Base64 content (responses also `size`), never as raw downloads or multipart uploads; each upload action sets its own request-size limit and the service checks media type, decoded size and file signature. Catalog photos shown in lists keep their `imageUrl`. |
