# Loyalty and rewards

Implemented in the backend and UI on 10 December 2026. Publish the updated SSDT schema and procedures before restarting the API. No live database was changed by this implementation.

## Customer workflow

1. Open **Your profile → Rewards wallet** to see available points and the latest 200 entries. The balance includes the entire ledger.
2. Buy from participating shops in INR without a coupon. Every shop in the purchase must participate.
3. Earn one point per ₹100 of eligible item spend after discounts. Delivery does not earn points. Points are credited only after payment and delivery of every shipment; partially cancelled purchases do not earn points.
4. At checkout enter whole points and choose Apply points. One point discounts ₹1, capped at 10% of item subtotal and the available balance. A coupon and points cannot be combined. Applying a coupon removes the points selection.
5. The API checks eligibility, balance and totals again inside the checkout transaction. The points debit, order, stock and invoice commit together. Failed checkout rolls back the debit; payment retries reuse the original purchase.
6. Order summaries and printable/PDF invoices identify the reward discount included in the total. The discount reduces the GST base through the existing tax calculation; GST is still included in selling prices.

## Shop participation and funding

Open **Administration / shop desk → Loyalty & rewards**. An owner, manager or platform administrator can opt the selected shop in. Participation is off by default. Staff can inspect permitted settings. The shop accepts its share of the invoice discount; this is a seller-funded promotion, with no platform reimbursement or cash-tender balance.

Eligibility is saved on each purchase. Disabling participation affects future purchases and preserves the terms of existing orders. There is no expiry in the initial policy; no points are silently forfeited. Expiry would require a separate announced policy and ledger operation.

## Refund and revision accounting

- Ledger entries are append-only through application operations: earned adjustments, redemption debits and redemption returns. Earlier entries remain visible.
- Full cancellation returns all redeemed points immediately and removes earned entitlement. Payment refunds remain the separate existing workflow.
- Completed customer/manual and linked-return refunds restore redeemed points proportionally to the original cash payment, rounded down to whole points and capped at the original redemption. Pending or rejected refunds do not restore points.
- Earned entitlement after refunds is based on the lower of current item spend after discounts and net cash retained after delivery. Further refunds post only the difference; this avoids issuing rewards twice.
- Automatic price-revision credits are tagged separately from customer/return refunds. A cheaper fulfilled substitution does not itself return redeemed points merely because its cash price changed.
- If a revised invoice can no longer use the original reward discount, whole unused points return to the wallet. Fractional point differences round down. The original points redeemed remain on the invoice as historical information; the current discount and ledger show the adjustment.
- Increased-price revisions require any extra balance to be collected before earning eligibility. Supplementary receipts are included in the calculation.
- If a customer already spent earned points before a refund reverses them, the ledger may become negative. Available points are zero until future earnings offset the adjustment. This is not a cash debt.

## Architecture and recovery

Customer wallet: GET /api/loyalty. Shop participation: GET / PUT /api/shops/{shopId}/loyalty with an explicit enabled boolean.

The flow follows controller → ILoyaltyService → ILoyaltyRepository → named stored procedures. Models are classes with get/set properties. Merchant consent is audited. Ledger, shop program and reconciliation tables use the repository schema conventions and named foreign keys.

Serializable transactions lock the parent order before the customer ledger range. Checkout balance checks and the debit use the same transaction. A filtered unique index allows one original redemption per order; reconciliation appends only the difference between entitlement and amounts already posted. Wallet reads use a consistent balance/entry transaction. A background worker checks up to 100 due orders each minute, scheduling each successful reconciliation five minutes later. Immediate payment, status, cancellation, revision and refund hooks provide the normal path; the worker recovers missed reconciliation work.

No marketing email subscription is implied by rewards. No live mail, payment or database deployment was performed.

## Manual release checks

- Publish the SSDT project on a backed-up development database and restart the API.
- Opt a shop in; place and fully deliver/pay a ₹500 eligible item purchase: expect 5 points.
- Spend 5 points on a new eligible purchase: expect ₹5 in the existing discount total, correct included GST and a single negative ledger entry. Repeating checkout must not debit again.
- Try redeeming the same balance concurrently and combining points with a coupon; only a valid server-calculated purchase may succeed.
- Cancel, partially refund, fully refund and revise a redeemed purchase; verify caps, whole-point rounding and unchanged original invoice versions.
- Test a paid order with extra revision receipts, a partially cancelled multi-shop purchase and a purchase containing a nonparticipating shop.
- Confirm that customers cannot read another wallet or change shop settings; staff cannot opt a shop in.

API and frontend production builds passed; Visual Studio SSDT compilation also passed and generated a DACPAC. SQL project includes, paired English/French resource keys and whitespace were checked. No test files were added and no automated test suites were run, as requested. Live financial workflows require the deployment checks above.
