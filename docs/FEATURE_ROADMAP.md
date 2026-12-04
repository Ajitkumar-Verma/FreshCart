# FreshCart feature roadmap

**Current-status notice - December 4, 2026:** Use [Application requirements and workflows](APPLICATION_REQUIREMENTS.md) for the current feature matrix, setup tasks, workflows, and prioritized remaining work. This document retains earlier proposals; source-verified status takes precedence over historical planning language.

Password recovery/change, wishlist/product details, team membership, reports, named account/order selection, Buy now, purchase documents/PDF/printing, notifications, and included-GST configuration are implemented. Payment/SMTP credentials and seller tax details still require deployment or business configuration. See the [UI page guide](../frontend/docs/UI_PAGES.md). Manual tracking, persistent checkout protection, payment recovery/reconciliation, returns, account security, private support and exports are now implemented. See [implementation evidence and deployment needs](REQUIREMENTS_IMPLEMENTATION.md).

| Requested feature | Current implementation | Proposed addition |
| --- | --- | --- |
| Buy several items or from two shops together | Checkout creates one customer order with a shop order for each shop and calculates one grand total. | Implemented in Cart and Orders. |
| Download or print an invoice | The Orders screen shows items and totals. The API now generates invoice JSON and printable PDF; download and print actions are connected in Orders. | Implemented in order details. |
| Customer and shipment information | New checkouts preserve customer, address, shop, branch, and time-window snapshots. Legacy orders expose their historical-data limitation. | Implemented in the purchase document view. |
| Email when order status changes | Placement and successful Razorpay verification trigger email. Fulfillment updates, cancellation and refund outcomes now create queued emails and inbox entries. | Implemented in Admin → Order emails. |
| In-app alerts | Order events now populate the existing notification read, mark-read, and delete APIs. | Implemented in Notifications and navigation. |

These findings come from the [order service](../src/BusinessLayer/FreshCart.Service/Orders/OrderService.cs), [order table](../src/DataLayer/FreshCart.Database/Tables/Orders.sql), and [Orders screen](../frontend/src/pages/OrdersPage.jsx).

## Invoice and complete order details

The implemented document view under **Orders → Details & actions** provides the saved purchase details below. Manual tracking references are implemented; carrier API integration remains separate.

| Section | Fields |
| --- | --- |
| Document identity | Unique invoice number, order number, issue date, and currency |
| Seller | Seller name and contact information, grouped by shop |
| Purchaser | Customer name and email, with billing details when collected |
| Delivery recipient | Recipient name, phone, complete delivery address, city, and postal code |
| Shipment per shop | Shop, dispatch branch, scheduled date and time, fulfillment status, and tracking reference when available |
| Items | Product, variant or pack size, quantity, unit price, line discount, and line total |
| Amount breakdown | Item subtotal, delivery fees, coupon discount, grand total, amount paid, refund amount, and remaining balance |
| Payment | Method, payment status, and a safe receipt or transaction reference |

Preserve customer, address, seller, item, and delivery-window details at checkout. An address edit or product price change must leave the historical document accurate. Older orders need an explicit indication when historical details are unavailable. Store the original billed total and show later refunds separately.

Use one shared document model for the page, printable layout, and downloadable PDF so all three show identical values. Enforce order ownership on both document and PDF requests, and restrict shop access to its own records. Include long-name wrapping, repeated table headers, and page numbers on multi-page documents. Browser printing can use print CSS and the browser print dialog. Direct PDF download needs a generated PDF response. [MDN printing guide](https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Media_queries/Printing)

New order documents include configured seller GST details and a saved breakdown of tax already included in prices. Statutory seller invoice issuance/numbering, credit notes, and filing are separate future requirements; see TAX-01 in the [requirements guide](APPLICATION_REQUIREMENTS.md#later-enhancements).

## Buying from two shops together

The default interpretation of “two orders at the same time” is one cart containing items from two shops. Each shop retains its delivery choice and fulfillment status. One checkout displays the overall amount.

| Example purchase | Amount |
| --- | ---: |
| Apples from Shop A, 2 packs at INR 100 | INR 200 |
| Vegetables from Shop B, 3 packs at INR 50 | INR 150 |
| Item subtotal | INR 350 |
| Delivery fees, INR 30 + INR 20 | INR 50 |
| Eligible 10% item discount | −INR 35 |
| **Grand total** | **INR 365** |

The current calculation is item subtotal plus delivery fees minus discount, with configured GST already included. The implemented preview calculates authoritative totals without reserving stock or capacity. Checkout repeats stock, coupon, delivery, and capacity validation before purchase.

Allocate the discount across eligible lines or shops deterministically so per-shop document amounts reconcile with the parent total. In this example, Shop A contributes INR 210 and Shop B INR 155 after their respective discounts and delivery fees. The current shop-order total query adds items and delivery without allocating the parent discount. Account for this when building invoices. [Shop order totals](../src/DataLayer/FreshCart.Database/Stored%20Procedures/Order_GetShopOrdersByOrderId.sql)

For two purchases already placed separately, add **Select orders → Download purchase summary** as a later feature. Keep each order and its document identifiers in that summary, with separate totals by currency. This is a distinct use case from the combined checkout assumption above.

## Emails and shipment progress

Send customer updates from the configured FreshCart business sender when an authorized administrator, owner, or staff member changes an order. Email content should include the order number, affected shop, previous and new status, change time, delivery details, and a link to the order.

For example, “Your Demo Orchard items in order FC-123 changed from Preparing to Ready. Delivery is scheduled for tomorrow, 10 am–12 pm.” Show each shop’s progress separately when another shop is still preparing its items.

Add events for order confirmation, preparing, ready, out for delivery, delivered, cancelled, payment received, and refund outcome. Include a customer-facing reason where appropriate. Show pending, sent, and failed notifications to administrators.

Save a pending notification in the same database transaction as the status update. A background worker sends it after commit, retries temporary failures, and records attempts. Use an event identifier to suppress duplicate processing and preserve event order. Email transport can still produce duplicates if delivery succeeds just before a worker crashes. The implemented SQL Server queue follows the transactional outbox principle described by Microsoft. [Transactional outbox pattern](https://learn.microsoft.com/en-us/azure/architecture/databases/guide/transactional-out-box-cosmos)

```mermaid
flowchart LR
    Update["Authorized order update"] --> Save["Save status, history, and notification"]
    Save --> Commit["Commit transaction"]
    Commit --> Timeline["Customer sees shipment progress"]
    Commit --> Worker["Background email worker"]
    Worker --> Mail["Send customer update"]
    Worker --> Retry["Retry and record failures"]
```

## Remaining features in recommended order

The current, detailed backlog is maintained in [Application requirements and workflows](APPLICATION_REQUIREMENTS.md#what-to-improve-next).

| Priority | Remaining feature | Current boundary |
| --- | --- | --- |
| Before public launch | Persistent duplicate-checkout protection, provider-event reconciliation, and payment recovery from Orders | Existing UI submit locking, signature verification, rollback, and the temporary saved-order payment panel cover only part of this workflow. |
| Before public launch | Deployment readiness, staff onboarding clarity, and repeatable release checks | Verify actual configuration and current source; historical infrastructure findings require rechecking. |
| Next | Shipment tracking, delivery exception details, and confirmation | Shop fulfillment status exists; carrier references and delivery proof are future work. |
| Next | Email verification and session-management screens | Password recovery/change and their frontend screens already exist. |
| Next | Customer refund progress and a distinct return-request workflow | Refund requests and external settlement recording exist; automatic provider refunds and returns remain separate. |
| Next | Paginated management/history views and consistent interaction states | Current named lookups and bounded search exist. |
| Later | Low-stock alerts, report exports, support history, and agreed seller tax-document extensions | Reporting, disputes, purchase PDFs, and included-GST snapshots already exist. |

Do not add invoices, GST display, notifications, wishlists, account recovery screens, Buy now, or team screens back to the pending list; verify and improve the existing implementations.

Keep the build, test, database-index, and deployment work from the [project review](PROJECT_REVIEW.md) alongside these features.

Acceptance checks should cover two shops with different delivery fees, a shop-specific coupon, rounding, zero discounts, and totals across multiple pages. Verify that changing an address later leaves the saved document accurate, another customer cannot download it, and refunded or unpaid orders display the correct amounts. For emails, test rollback, repeated status requests, temporary SMTP failure, and different shipment statuses within one customer order.

This roadmap is based on source inspection. Combined multi-shop checkout and GST-inclusive pricing are established behavior. Future work still needs explicit business decisions on seller statutory document issuance, return policy, and delivery-provider integration. Keep those decisions separate from already implemented purchase documents and tax snapshots.
