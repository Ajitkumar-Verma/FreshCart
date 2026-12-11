# Quality reports, evidence and shopping reminders

## Reporting and reviewing product issues

Customers open Your orders → Order details → Get help → Report item quality or shortage. Select a delivered item, issue type, affected quantity and explanation. Types are damaged, poor quality/spoiled, short delivery and wrong item. Reporting is independent of the shop's return eligibility; a report does not promise a return or refund.

The API verifies the customer owns the order, the item belongs to its delivered shop shipment, and the positive affected quantity does not exceed the purchased quantity less quantities already covered by open reports. Three decimal places are supported. Product/unit names are captured with the report so the review remains understandable.

Evidence is optional. Initial reports and subsequent replies can carry private JPEG, PNG or PDF files. Existing support upload rules enforce file signatures, a 5 MB file limit, 10 attachments per case and 25 MB total per case. Downloads require case-participant authorization: the purchaser, authorized staff of the assigned shop, or platform support. Files are not public product images. If the report saves but the evidence upload fails, retry uploads to the saved message; a second report is not created.

Shop teams open Shop desk → Customer support → the reported case. Review quality report requires an explanation and an outcome:

| Outcome | Result |
| --- | --- |
| Resolved | Closes the report with the agreed finding/next step |
| Declined | Closes it with an explanation visible to the customer |
| Escalated | Records the explanation and keeps the case open for further review |

Review notes are retained as attributed conversation messages, and customer notifications are queued through the existing support notification flow. Reopening clears the current outcome but retains messages and evidence. Staff must use the review action to close quality cases. Customers may close their own complaint without a staff outcome; that closure is recorded in the conversation.

Outcomes do not transfer money, create replacement orders or restock perishable goods. Use the existing return/refund/payment workflows when a monetary remedy is agreed, and record references/next steps in the case. Escalation is a review state in the existing support workflow; it does not invoke an external ticketing service.

### API

- POST `/api/orders/{orderId}/support` accepts optional `orderItemId`, `issueType` (1–4) and `affectedQuantity`, alongside `shopOrderId`, `subject` and `message`. All three quality fields must be provided together.
- PUT `/api/support/{caseId}/quality-resolution` accepts `resolution` (1 resolved, 2 declined, 3 escalated) and a required `note`. Service authorization checks shop scope or platform administration. Repeating the same outcome/note does not append another review message.
- Existing support attachment upload/download endpoints enforce ownership and file limits. Ordinary support cases remain supported.

## Saved-basket reminders

Open Saved items → Shopping reminders. Select a basket and date, optionally enter a repeat interval of 1–365 days, then save. Due reminders are shown when visiting Saved items, using the browser's local date for display. They link to the basket, where prices, quantities and availability can be reviewed before adding products to the cart.

Done for now clears a one-time reminder or advances a repeating reminder. The API compares the acknowledged date before updating, so a retried acknowledgement cannot advance the same occurrence twice. Recurrence advances from the later of the stored date and current UTC date. Reminder configuration accepts a one-day tolerance around the current UTC date to accommodate local dates and can be scheduled up to 366 days ahead. Turn off reminder clears both date and recurrence.

Reminders are private persisted drafts shown in Saved items. They send no background email/push notifications and never submit checkout or charge a customer. Unavailable saved products remain marked in the basket; adding available products preserves the saved pack instead of silently changing to another pack. Checkout remains authoritative for stock, delivery, prices, tax and offers.

### API

- PUT `/api/wishlists/{wishlistId}/reminder` accepts `reminderOn` (date or null) and `repeatDays` (1–365 or null). Null date and null interval disable the reminder.
- POST `/api/wishlists/{wishlistId}/reminder/complete` accepts the `reminderOn` date being acknowledged. It creates no cart/order/payment.
- Wishlist listing/detail responses include `reminderOn` and `repeatDays`. All reminder writes verify ownership.

## Deployment and acceptance

Publish the SSDT database project before restarting the API: SupportCases and Wishlists gain fields, quality reads/writes change, and the new resolution/reminder procedures are included in the project. Existing generic cases default to no quality issue and existing baskets have reminders disabled.

Compile checks do not validate a running database. After publishing, use disposable data to check customer/shop/admin boundaries, foreign order/item/attachment rejection, quantity and open-report bounds, invalid file signatures/sizes, upload retry without duplicate reports, outcome/reopen history, one-time/repeating/disabled reminders, duplicate acknowledgement, deleted baskets and unavailable saved packs. No automated test files are added by this feature.
