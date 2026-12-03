# FreshCart feature roadmap

Password recovery, reset, and authenticated password-change APIs are also implemented; their frontend screens remain to be connected. The first order API implementation provides checkout preview, saved purchase details, invoice JSON/PDF, an order timeline, and queued status emails with customer inbox entries. See the API reference for routes, deployment, and remaining limitations. The frontend actions and wider roadmap below describe follow-up work. The [project tour](PROJECT_TOUR.md) covers the screens available today.

| Requested feature | Current implementation | Proposed addition |
| --- | --- | --- |
| Buy several items or from two shops together | Checkout creates one customer order with a shop order for each shop and calculates one grand total. | Show the full amount breakdown before purchase and in order details. |
| Download or print an invoice | The Orders screen shows items and totals. The API now generates invoice JSON and printable PDF; frontend actions remain to be connected. | Add **Download PDF** and **Print** to order details. |
| Customer and shipment information | New checkouts preserve customer, address, shop, branch, and time-window snapshots. Legacy orders expose their historical-data limitation. | Display the saved details alongside each shipment in the frontend. |
| Email when order status changes | Placement and successful Razorpay verification trigger email. Fulfillment updates, cancellation and refund outcomes now create queued emails and inbox entries. | Connect delivery monitoring to the admin UI. |
| In-app alerts | Order events now populate the existing notification read, mark-read, and delete APIs. | Add a notification screen and unread count. |

These findings come from the [order service](../src/BusinessLayer/FreshCart.Service/Orders/OrderService.cs), [order table](../src/DataLayer/FreshCart.Database/Tables/Orders.sql), and [Orders screen](../frontend/src/pages/OrdersPage.jsx).

## Invoice and complete order details

Add a document view under **Orders → Details & actions** containing the following information.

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

Before implementing invoice issuance, confirm which seller issues the invoice for each shop and how tax fields apply to this business. The current totals have no explicit tax breakdown. A combined purchase summary can group seller documents under the parent order.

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

The current calculation is item subtotal plus delivery fees minus discount. The server must calculate the authoritative total. Add a checkout preview that uses the same pricing rules, then revalidate stock, coupon eligibility, and slot capacity when placing the order.

Allocate the discount across eligible lines or shops deterministically so per-shop document amounts reconcile with the parent total. In this example, Shop A contributes INR 210 and Shop B INR 155 after their respective discounts and delivery fees. The current shop-order total query adds items and delivery without allocating the parent discount. Account for this when building invoices. [Shop order totals](../src/DataLayer/FreshCart.Database/Stored%20Procedures/Order_GetShopOrdersByOrderId.sql)

For two purchases already placed separately, add **Select orders → Download purchase summary** as a later feature. Keep each order and its document identifiers in that summary, with separate totals by currency. This is a distinct use case from the combined checkout assumption above.

## Emails and shipment progress

Send customer updates from the configured FreshCart business sender when an authorized administrator, owner, or staff member changes an order. Email content should include the order number, affected shop, previous and new status, change time, delivery details, and a link to the order.

For example, “Your Demo Orchard items in order FC-123 changed from Preparing to Ready. Delivery is scheduled for tomorrow, 10 am–12 pm.” Show each shop’s progress separately when another shop is still preparing its items.

Add events for order confirmation, preparing, ready, out for delivery, delivered, cancelled, payment received, and refund outcome. Include a customer-facing reason where appropriate. Show pending, sent, and failed notifications to administrators.

Save a pending notification in the same database transaction as the status update. A background worker sends it after commit, retries temporary failures, and records attempts. Use an event identifier to suppress duplicate processing and preserve event order. Email transport can still produce duplicates if delivery succeeds just before a worker crashes. This proposed SQL Server design applies the transactional outbox principle described by Microsoft. [Transactional outbox pattern](https://learn.microsoft.com/en-us/azure/architecture/databases/guide/transactional-out-box-cosmos)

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

| Priority | Feature | Customer or operator benefit |
| --- | --- | --- |
| First | Order snapshots, complete amount breakdown, PDF and printing | Customers can keep an accurate purchase record. |
| First | Status emails, order timeline, and notifications | Customers understand what changed and which shop is delivering. |
| Next | Checkout retry protection and payment reconciliation | Double-clicks and interrupted payment flows can be recovered consistently. |
| Next | Shipment tracking reference, delivery updates, failed-delivery reason, and proof of delivery | Staff and customers can follow each delivery through completion. |
| Next | Connect password recovery/change screens; add verified email and session management UI | Password APIs and session revocation are implemented; frontend recovery and additional account controls remain. |
| Next | Wishlist screen and product detail screen | Connect the existing wishlist and catalog APIs to an easier shopping experience. |
| Next | Shop-owner account creation and staff membership screens | Administrators and owners can complete onboarding through the UI. |
| Later | Return requests, refund progress, and customer support history | Customers can track issues after delivery. |
| Later | Low-stock alerts and sales exports | Shops can plan restocking and review performance. |

Keep the build, test, database-index, and deployment work from the [project review](PROJECT_REVIEW.md) alongside these features.

Acceptance checks should cover two shops with different delivery fees, a shop-specific coupon, rounding, zero discounts, and totals across multiple pages. Verify that changing an address later leaves the saved document accurate, another customer cannot download it, and refunded or unpaid orders display the correct amounts. For emails, test rollback, repeated status requests, temporary SMTP failure, and different shipment statuses within one customer order.

This roadmap is based on source inspection. Product choices still needed before implementation are the invoice issuer and tax treatment, the preferred combined-order behavior, and whether shipment tracking will be entered manually or connected to a delivery provider.
