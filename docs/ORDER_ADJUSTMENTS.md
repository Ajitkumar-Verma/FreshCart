# Order alternatives, actual weights and revised invoices

## Customer and shop workflow

1. At checkout, customers choose a per-item alternative preference. No substitution remains the default.
2. In Shop orders, open View items. Propose an alternative product/pack and reason, or use Record actual packed weight for products whose unit name is kg, g, kilogram(s) or gram(s).
3. The customer receives an inbox notification and queued email. Order details display the proposed quantity, GST percentage and old/new grand totals.
4. Approve applies the stock allocation, order line, amount changes and a numbered invoice revision in one database transaction. Decline records the decision without changing amounts or stock.
5. Pending proposals block Ready and later shipment states. Prices, GST configuration and the proposed total are checked again at approval; stale proposals must be declined and proposed again.
6. Invoice/PDF shows the latest numbered revision. Previous invoice versions, including the original, are downloadable from invoice history. These are FreshCart purchase documents; statutory e-invoicing and government credit/debit-note submission are separate integrations.

Actual-weight adjustments retain the originally purchased unit price and GST classification. The customer approves the exact final quantity and total, so estimated weights never authorize an automatic increase. One approved adjustment per order line is supported. Quantity must be positive and have at most three decimal places. Alternatives retain the same unit name; changing the meaning of a pack is not supported.

## Amounts and settlements

- Prices include GST. The revised affected line extracts tax using the saved seller/delivery states. Unchanged lines and delivery retain their saved tax amounts.
- The originally allocated monetary line discount is preserved, capped at the revised line amount. Substitution approval does not reapply or stack coupons.
- Unpaid COD: update the collection amount before the existing cash receipt workflow.
- Paid order with a lower total: create a pending refund request. The existing administrator refund workflow must record the actual external refund reference before it is treated as completed.
- Paid order with a higher total: show the remaining balance. In Manage order, an administrator records the full externally collected balance and its unique receipt. This records funds already received; it does not charge a card.
- Unpaid Razorpay: complete the original payment before approving an adjustment. Never modify the amount of an existing gateway order.
- Pending refunds block subsequent adjustments. Completed refunds and supplementary receipts are included in the net paid balance. If a further refund would exceed the original payment's remaining refundable capacity, approval is rejected for external reconciliation; automatic refunds of supplementary receipts are not supported.

## API

All endpoints require authentication and return the standard API envelope, except successful PDF downloads.

| Method and path | Scope and behavior |
| --- | --- |
| GET /api/shipments/{shopOrderId}/substitutions | Customer owning the parent order or operator managing the shop; list proposals and decisions |
| POST /api/shipments/{shopOrderId}/substitutions | Authorized shop operator; body contains orderItemId, productVariantId, optional quantity, reason |
| PUT /api/shipments/{shopOrderId}/substitutions/{proposalId}/decision | Owning customer; body contains approve |
| POST /api/orders/{orderId}/revision-balance | Platform administrator; body contains amount and receiptReference; amount must match the outstanding balance |
| GET /api/orders/{orderId}/invoices/{revisionNumber}/pdf | Owning customer or platform administrator; zero returns the original invoice |

Invalid values return 400; unauthenticated calls return 401; unauthorized shop scope returns 403; unavailable/foreign customer resources return 404; stale proposals, invalid transitions or unsettled refunds return 409. Unexpected failures return the standard 500 response with a trace reference.

## Deployment and validation

Publish the SSDT FreshCart.Database project before restarting the API. It adds OrderRevisions, OrderBalanceReceipts and OrderDocumentCurrent and publishes the changed procedures. Existing order documents remain preserved. Existing pending proposals created before the new quote fields were added should be declined and proposed again.

API and frontend builds are compile checks. Database publishing and disposable-data acceptance checks are still required: price increase/decrease, tax classification change, actual weight increase/decrease, stale quote, duplicate approval, concurrent approvals, insufficient stock, COD collection, paid balance receipt, pending/completed refund, cancellation stock restoration, owner/shop authorization and all PDF versions. No live payment, email or database migration is executed by this implementation step.
