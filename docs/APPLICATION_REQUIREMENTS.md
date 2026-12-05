# FreshCart application requirements and workflows

Reviewed against the source on December 4, 2026.

This guide explains what FreshCart does today, how to use its main workflows, and what to improve next. It is a requirements checklist for the project owner, developers, shop operators, and people checking the application.

**Start with the current features and setup checklist.** Payment recovery, returns, account security, support, exports and paginated searches are now implemented. See [implementation and deployment details](REQUIREMENTS_IMPLEMENTATION.md) for evidence and remaining launch tasks.

## Contents

- [Application overview](#application-overview)
- [Roles and access](#roles-and-access)
- [Current pages and features](#current-pages-and-features)
- [Setup required before using the application](#setup-required-before-using-the-application)
- [Customer purchase workflow](#customer-purchase-workflow)
- [Shop setup and fulfillment workflow](#shop-setup-and-fulfillment-workflow)
- [Payments, GST, invoices, and notifications](#payments-gst-invoices-and-notifications)
- [What to improve next](#what-to-improve-next)
- [Manual acceptance checklist](#manual-acceptance-checklist)
- [Troubleshooting](#troubleshooting)
- [Architecture and documentation rules](#architecture-and-documentation-rules)
- [Glossary and reference documents](#glossary-and-reference-documents)

## Application overview

FreshCart is a marketplace where customers purchase products from one or more local shops. A shop maintains its branches, products, stock, delivery coverage, and delivery time slots. The platform administrator manages platform accounts, categories, shop approval, and administrative operations.

One combined checkout creates one customer order and one child shop order for each participating shop. Shops can fulfill their parts separately. Buy now purchases one selected product variant without reading or changing the saved cart.

```mermaid
flowchart LR
    Customer["Customer"] --> UI["React storefront"]
    Operator["Shop owner, manager, or staff"] --> UI
    Admin["Platform administrator"] --> UI
    UI --> API["ASP.NET Core API"]
    API --> Services["Services: permissions and business rules"]
    Services --> Repositories["Repositories: stored procedure calls"]
    Repositories --> DB["SQL Server"]
    Services --> Gateway["Configured Razorpay gateway"]
    DB --> Queue["Saved order-email queue"]
    Queue --> Worker["Background email worker"]
    Worker --> SMTP["Configured SMTP service"]
```

Implementation in the repository does not prove that the running database, API, payment credentials, and email service are configured. Keep source status and deployment readiness separate.

## Roles and access

| Role or scope | Main responsibilities | Important boundary |
| --- | --- | --- |
| Visitor | Browse products, categories, product details, and approved shops | Adding to cart or buying prompts sign-in. |
| Customer | Manage own profile, addresses, wishlists, cart, purchases, notifications, and eligible order actions | Another customer's order or invoice must remain inaccessible. |
| ShopOwner application role | Create/manage shops and perform permitted shop operations | Ownership or another authorized relationship determines shop access. |
| ShopStaff application role | Access permitted shop operations | Membership in one shop does not grant access to another shop. |
| Staff shop membership | Work with the assigned shop's catalog, stock, delivery, and orders as permitted | Does not grant the Manager membership permission. |
| Manager shop membership | Perform assigned shop operations and manage team/GST settings under the service checks | Manager is a shop membership role, not a platform administrator role. |
| PlatformAdmin | Platform accounts, categories, approvals, reports, customer-order lookup, COD receipt confirmation, and moderation | Administrative access must still follow the documented endpoint permissions. |

Application roles and shop membership roles are separate. Adding someone to a team does not by itself establish that their application role exposes every Shop desk screen. The Team screen shows both roles and explains missing Shop desk access. Membership never silently promotes an account.

## Current pages and features

Status meanings: **Implemented** means the relevant source exists; **Configuration required** means an operator must supply deployment or business settings; **Partial** means a useful part exists but a described gap remains; **Proposed** means future work; **Needs verification** means a historical finding or live behavior still needs checking.

| Area / page | Current functionality | Status and limits |
| --- | --- | --- |
| Home, Shop, category results | Browse, search, filter, view availability, add to cart, and Buy now | Implemented; requires approved shops and sellable products. |
| Product details | Description, gallery, variant/quantity selection, reviews, wishlist, and configured GST information | Implemented. |
| Sign in / registration | Customer account creation and sign-in; return to the selected shopping action | Implemented; checkout is never submitted automatically after login. |
| Forgot/reset/change password | Recovery email, reset link, password change, and session invalidation | Implemented; SMTP, trusted reset URL, and deployment key storage need configuration. |
| Profile and Addresses | Contact details, addresses, state/UT selection, email verification and active sessions | Implemented; verification needs SMTP and a trusted verification URL. |
| Wishlists | Create/rename/delete lists; save/remove products; add saved products to the cart | Implemented. |
| Cart checkout | Quantity edits, address, per-shop branch/date/slot, offers, one coupon, preview, and payment choice | Implemented; preview reserves nothing. |
| Buy now | Purchase a chosen variant/quantity with the same delivery, offer, payment, and GST rules | Implemented; saved cart remains unchanged. |
| Orders and purchase documents | Order/payment states, saved customer and shipment details, GST, PDF download, printing, reorder, and eligible actions | Implemented; old orders can lack historical snapshots. |
| Order support | Owned order/shipment cases, attributed messages, close/reopen and private attachments | Implemented; shop teams see only cases assigned to their shipments. |
| Notifications and order emails | Inbox, unread count, status timeline, durable email queue, retries, and administrator delivery history | Implemented; real email delivery requires SMTP. |
| Shops & branches | Shop/branch management, approval/suspension, and permitted platform-fee settings | Implemented. |
| Products & media | Product, variant, activation, image upload/URL, and product GST settings | Implemented; public availability depends on shop/category/product/variant status. |
| Inventory and Delivery | Branch stock, adjustments, configurable thresholds, active low-stock alerts, delivery coverage and slots | Implemented; stock and capacity are rechecked at purchase. |
| GST settings | Product HSN/rate and branch seller GSTIN/delivery SAC/rate | Implemented; business values must be configured and verified. |
| Team | Named/email search with pages, application-role eligibility and Staff/Manager membership management | Implemented; platform and shop roles remain separate. |
| Sales reports and Coupons | Scoped sales/product/stock reports, safe CSV exports and coupon maintenance | Implemented; report dates are UTC and currencies are identified without conversion. |
| Admin customer orders | Paginated order/customer/product search, purchase documents, support and COD receipt recording | Implemented; existing bounded array search remains available. |
| Refunds, disputes, moderation, audit | Requests, administrative resolution/settlement recording, review moderation, and audit search | Implemented; refund money is processed externally. |
| Online-payment recovery | Persistent checkout identities, replay, existing-order payment continuation, signed events and background reconciliation | Implemented; configure and verify real Razorpay keys/webhook delivery. |
| Shipment tracking and returns | Manual tracking/exception/confirmation and configured item returns with review history and refund linkage | Implemented; returns stay disabled until a shop configures its policy. |

See the [complete UI page guide](../frontend/docs/UI_PAGES.md) and [API reference](API_DOCUMENTATION.md) for the existing contracts.

## Setup required before using the application

### Technical setup

- [ ] Install .NET 8 SDK/runtime, PowerShell 7.4+, Node.js 24+ and the repository's development prerequisites and follow [Getting started](GETTING_STARTED.md).
- [ ] Build and publish the current SSDT SQL project to the intended development database.
- [ ] Configure the database connection, JWT signing configuration, API URL, frontend URL, and allowed CORS origins.
- [ ] Build/restart the API after backend changes and refresh the frontend after UI changes.
- [ ] Bootstrap the first administrator using the documented bootstrap workflow.
- [ ] Configure matching Razorpay keys and a separate webhook signing secret; verify signed test-mode delivery.
- [ ] Configure EmailVerification:VerifyUrl and DataProtection:KeyDirectory. Keep secrets and the durable key ring outside source control.
- [ ] Configure SMTP, the trusted password-reset URL, order-notification links, and persistent Data Protection keys for the deployment.
- [ ] Check real payment and email delivery in an appropriate test environment; a successful build or local mock is insufficient evidence of a working external account.

### Shop readiness

- [ ] Create the shop and obtain platform approval.
- [ ] Create an active dispatch branch.
- [ ] Create an active category, product, and default/selected active variant.
- [ ] Create inventory for the branch/variant and add stock.
- [ ] Configure a delivery zone covering the customer's postal code and an achievable minimum order.
- [ ] Configure active delivery slots with available dated capacity.
- [ ] Configure verified product HSN/GST rate, seller registration, and delivery SAC/GST settings where applicable.
- [ ] Check the staff member's application role and shop membership before handing over operations.

These are setup tasks for existing functionality, not reasons to rebuild the same features.

## Customer purchase workflow

```mermaid
flowchart TD
    Browse["Browse products and choose a variant"] --> Choice{"Purchase route"}
    Choice --> Cart["Add to cart: keep several items"]
    Choice --> Direct["Buy now: selected item only"]
    Cart --> Auth{"Signed in?"}
    Direct --> Auth
    Auth -->|No| Login["Sign in or register; keep intended selection"]
    Auth -->|Yes| Delivery["Choose address and per-shop delivery"]
    Login --> Delivery
    Delivery --> Offer["Choose an eligible offer or enter one coupon"]
    Offer --> Preview["Review server totals and included GST"]
    Preview --> Pay{"Choose available payment method"}
    Pay --> COD["COD: order created; collection remains pending"]
    Pay --> Online["Razorpay: create payment and verify result"]
    COD --> Orders["Orders: details, shipments, invoice, and updates"]
    Online --> Orders
```

1. Browse by name/category and choose the required pack and quantity.
2. Choose Cart for a combined purchase or Buy now for the selected variant. A guest signs in before a protected action proceeds.
3. Select an owned delivery address. Each participating shop needs a branch, delivery date, and available slot serving that address.
4. Apply one eligible coupon if desired. Offer-card savings are estimates; checkout preview is authoritative.
5. Review subtotal, delivery fees, discount, grand total, and the included-GST breakdown.
6. Choose COD or configured Razorpay and explicitly select Place order.
7. Open Orders for shipment progress, payment state, purchase details, PDF download, or Print / Save as PDF.
8. Use cancellation, refund, dispute, and review controls only when the API considers the order/payment eligible.

Business rules to preserve:

- One combined checkout has one grand total and a separate child order for each shop.
- Direct purchase does not add to, remove from, or clear the saved cart.
- A preview reserves neither stock nor delivery capacity; checkout revalidates both.
- The server calculates prices, discounts, delivery fees, stock changes, and tax amounts.
- Product prices and configured delivery fees already include GST. GST must not be added again.
- Validation or failed payment creation must not leave partial local orders, stock deductions, cart changes, or coupon usage.

## Shop setup and fulfillment workflow

```mermaid
flowchart LR
    Account["Create eligible operator account"] --> Shop["Create shop and branch"]
    Shop --> Approve["Administrator approves shop"]
    Approve --> Catalog["Set category, products, variants, and images"]
    Catalog --> Configure["Add stock, delivery coverage, slots, and GST settings"]
    Configure --> Purchase["Customer places order"]
    Purchase --> Fulfill["Operator fulfills own shop order"]
    Fulfill --> Update["Customer sees status and notifications"]
```

Use Shop orders to operate on the selected shop's shipment. The regular forward progression is:

```mermaid
stateDiagram-v2
    [*] --> New
    New --> Confirmed
    Confirmed --> Preparing
    Preparing --> Ready
    Ready --> OutForDelivery
    OutForDelivery --> Delivered
```

The diagram shows the normal path, not every API transition. Cancellation is a separate controlled action; customers currently cancel only eligible New/Confirmed orders. Follow the server's transition rules instead of editing status numbers directly.

Order status and payment status answer different questions. A COD order can be Delivered while payment is still Pending. A platform administrator records an eligible COD receipt after delivery. A paid order can also be Cancelled and require separate refund processing; cancellation does not erase its payment record.

## Payments, GST, invoices, and notifications

### Payment behavior

| Situation | Current application behavior | What still needs improvement |
| --- | --- | --- |
| Razorpay keys absent | Online payment unavailable; COD remains available; direct API checkout gets a readable error | Operator configuration guidance can be clearer. |
| Provider rejects creation or is unavailable | Controlled rollback, persistent retry identity and receipt lookup for uncertain creation | Retry the same purchase identity; review changed quotes. |
| Payment popup closes after order creation | Continue payment in Orders or Checkout reuses the saved provider order | Configure and verify the real gateway. |
| Client reports payment success | Signature and captured provider payment are checked; signed events and polling reconcile saved payments | Verify real callback/webhook delivery before launch. |
| Refund approved | Administrator records external settlement; customer sees refund/return progress | Automated provider refund execution remains separate. |

### Included GST and saved documents

Configure the actual product rate/HSN and branch registration/delivery classification. The application cannot infer the correct tax rate from a product name. A configured zero rate and missing settings are different states.

The current calculation extracts included tax from the discounted gross amount. For illustration, a gross amount of INR 118 with a configured 18% rate contains INR 100 before GST and INR 18 GST; the amount charged remains INR 118. This illustrates the calculation, not a tax-rate recommendation for a product or delivery service.

The selected branch's registration state and the customer's delivery state determine the implemented CGST/SGST, applicable UTGST, or IGST split. New purchase documents save the rates, amounts, HSN/SAC, seller GSTIN, and supply-state names/codes. Subsequent profile, address, price, and tax-setting changes must not rewrite that document. Old documents without the relevant snapshot must disclose the limitation.

The purchase page, browser print view, PDF, and order summary should agree. A purchase document with a GST breakdown is not evidence that statutory seller invoice numbering, tax credit notes, return filing, or e-invoicing has been implemented.

### Order updates

```mermaid
sequenceDiagram
    participant Operator as Authorized operator
    participant API as Order service
    participant DB as SQL Server
    participant Worker as Email worker
    participant Customer as Customer
    Operator->>API: Change permitted shop-order status
    API->>DB: Save status, history, inbox, and queued email
    DB-->>API: Commit transaction
    API-->>Customer: Updated order timeline and inbox
    Worker->>DB: Claim queued message
    Worker->>Customer: Send configured email
    Worker->>DB: Record success or retry
```

Email delivery happens after the business transaction commits. A pending/failed email is different from a failed order update. The queue already retries failures; email transport can still duplicate a message after an interrupted send. Do not describe it as guaranteed exactly-once delivery.

## What to improve next

These are the agreed requirements with source status updated after the December 4 implementation. Acceptance criteria remain the workflow checklist. See the [implementation record](REQUIREMENTS_IMPLEMENTATION.md) for delivered behavior, verification and limitations.

### Before public launch

| ID / current status | Requirement and benefit | Backend / UI work | Dependencies | Acceptance criteria |
| --- | --- | --- | --- | --- |
| PAY-01 / Implemented | Server-side duplicate-checkout protection prevents repeated orders after retries or reconnects. | Extend both cart/direct checkout with persistent request identity and replay handling; retain UI submit locking. | Existing transaction, order, stock, and coupon workflows. | Repeating/concurrently sending the same authorized request creates one order, one stock deduction, and one coupon usage; a changed payload cannot silently reuse it; another customer cannot access its result. |
| PAY-02 / Implemented | Reconcile online payments when the browser closes or a provider response is uncertain. | Add verified provider-event processing, duplicate-event handling, and server reconciliation; expose safe pending/reconciled results. | Provider test account and documented signing/configuration rules; coordinate with PAY-01. | Verified success reaches Paid without the browser callback; invalid signatures are rejected; duplicate/late events cannot double-apply money or move a terminal payment backward. |
| PAY-03 / Implemented | Let customers continue payment from Orders after navigating away. | Add an owned pending-order recovery operation and a clear Continue payment action using the existing order. | PAY-02; persisted gateway reference and permitted order/payment state. | Reload, sign-in, and a closed popup can recover the same pending order; paid/cancelled orders cannot start another charge; recovery never creates another stock deduction. |
| OPS-01 / Implemented | Make staff onboarding and role requirements understandable. | Show account/application role eligibility alongside shop membership; explain unavailable permissions and guide administrators to the permitted account workflow. | Existing account, membership, and authorization services. | Owner/Manager can select a named eligible account; Staff cannot manage team/GST settings; the operator can identify why an account lacks Shop desk access; unrelated shops remain inaccessible. |
| OPS-02 / Implemented | Provide a deployment/shop readiness checklist with actionable missing settings. | Add a restricted readiness view for database schema, integrations, and shop setup; expose availability, never secrets. | Current configuration, stock, branch, zone, slot, and GST services. | Operators see what to configure before checkout; missing payment/SMTP/GST settings are distinguished from code failures; customer-facing errors remain readable and safe. |
| ENG-01 / Implemented | Make a repeatable release check before deployment. | Add build/check automation using existing scripts where practical; retain a manual critical-flow checklist. | Suitable runner and disposable SQL/SMTP/provider fixtures. | API, SQL, frontend, and standards checks run from a clean checkout; failure is visible before release; logs contain no credentials. No additional test files are required by this documentation change. |
| ENG-02 / Audited; follow-up open | Recheck runtime support, deployed dependencies, health/readiness, database-index warnings, and repository-local settings. | Audit current source/deployment and turn confirmed findings into focused migrations or configuration tasks. | Existing project review and actual deployment inventory. | Each older finding is confirmed or closed with evidence; framework/dependency choices are documented; health exposes no secrets; any index migration preserves existing uniqueness/data. |

PAY-01 through PAY-03 should be designed together before enabling automated production recovery. An unknown external payment outcome must be reconciled rather than treated as proof that no payment/order exists.

The runtime now targets .NET 8; health/readiness endpoints and password/verification rate limits exist. The Identity index-width repair is implemented in the SQL schema and focused migration; the backed-up local database passed readiness after migration on December 6, 2026. Apply it separately to other deployments. The tracked generated/local-configuration finding remains a separate release task. No account keys were truncated or local work deleted.

### Next improvements

| ID / current status | Requirement and benefit | Backend / UI work | Dependencies | Acceptance criteria |
| --- | --- | --- | --- | --- |
| DEL-01 / Implemented | Add a tracking reference and understandable delivery exceptions per shop shipment. | Persist restricted tracking updates, courier/reference details, failed-delivery reason, and delivery confirmation; show them in the shipment timeline. | Existing shop-order permissions/status rules; choose a delivery integration before provider-specific work. | Tracking for Shop A never changes Shop B; customers see the correct reference/reason; unrelated staff cannot edit or read it. |
| ACC-01 / Implemented | Add verified-email and session-management controls. | Define verification/resend and owned-session operations; add verification state and sign-out-other-sessions UI. | Existing account/session/password-recovery behavior and SMTP. | Codes/links cannot be reused across accounts; expired verification fails safely; revoking another session ends it without exposing its tokens. |
| REF-01 / Implemented | Show refund-request progress to the customer. | Add an owned refund history/status view with requested/completed/rejected amounts and safe outcome messages. | Existing refund reservation/settlement and notification workflows. | A partial refund remains distinguishable from a full refund; the original billed total is unchanged; another customer cannot see the request. |
| RET-01 / Implemented | Introduce returns as a separate post-delivery workflow. | Capture selected purchased items, requested quantity, reason, and review/status history; connect an approved result to the refund workflow. | Define the shop's return window, product eligibility, collection process, and refund policy before implementation. | Unpurchased/excess quantities are rejected; duplicate requests cannot exceed purchased quantity; approvals and financial outcomes remain traceable. |
| UX-01 / Implemented | Make large order/catalog/team lists easier to navigate. | Add appropriate server pagination/filtering and consistent loading, empty, validation, and retry states; continue showing names and order numbers. | Existing bounded search and list endpoints. | Older matching orders remain reachable; duplicate names are distinguishable by email/reference; screens work with keyboard and mobile layouts without requiring remembered IDs. |

### Later enhancements

| ID / current status | Requirement and benefit | Backend / UI work | Dependencies | Acceptance criteria |
| --- | --- | --- | --- | --- |
| INV-01 / Implemented | Turn low-stock reporting into actionable alerts. | Configurable per-branch/variant thresholds and a scoped alert view; optionally notify operators. | Existing stock/reporting data and notification rules. | Crossing a threshold creates the appropriate alert; repeated reads do not send duplicates; restocking resolves the active condition. |
| REP-01 / Implemented | Export useful sales and inventory reports. | Add scoped downloadable exports using the same report filters and recorded order values. | Existing reporting permissions and agreed export columns. | Export and on-screen totals agree; dates/currency are explicit; spreadsheet-compatible output cannot execute untrusted formula cells. |
| SUP-01 / Implemented | Give customers and operators a shared support history. | Link messages/attachments to owned orders or disputes and expose permitted updates. | Existing dispute flow, upload policy, and support ownership decisions. | Only permitted participants can access the case; replies retain attribution/time; notification failures do not erase case updates. |
| TAX-01 / Deferred by scope decision | Extend purchase documents into the agreed seller tax-document workflow where required. | Specify seller document identity/numbering, billing fields, credit notes, and any statutory integration separately from the current GST snapshot. | Verified seller/accounting requirements and refund/return behavior. | Each seller's document and any later adjustment are traceable and reconcile; original issued documents are preserved; statutory completion is not inferred from a generic purchase PDF. |

The chosen approach is manual tracking and explicit shop return policies, retaining purchase documents and saved GST breakdowns. Carrier APIs and statutory seller accounting/e-invoicing require separately agreed provider requirements.

## Manual acceptance checklist

Use disposable accounts and a test database. Existing automation can support these checks; no new test files are requested by this guide.

### Customer and pricing

- [ ] Browse as a guest; Add to cart and Buy now explain sign-in and preserve the intended selection.
- [ ] Wrong credentials do not place an order or lose the pending selection.
- [ ] Buy now with a populated cart leaves every saved cart line unchanged.
- [ ] One cart with items from two shops creates one customer order with two independently visible shop shipments.
- [ ] A shop coupon discounts only its eligible items; replacing/removing it recalculates the total.
- [ ] Included GST, discounts, delivery fees, shipment totals, and grand total reconcile without adding GST twice.
- [ ] Same-state, interstate, applicable UTGST, configured zero-rate, and missing-configuration cases are distinguishable.
- [ ] Insufficient stock, unsupported postal code, full slot, and stale offers fail with readable feedback.

### Payment, history, and access

- [ ] Unconfigured online payment is unavailable; COD can still be selected.
- [ ] Failed provider creation leaves the local cart, stock, coupon usage, and order data consistent.
- [ ] A successful provider result is verified before showing Paid; a failed/invalid verification cannot mark payment paid.
- [ ] Orders reopens the same pending provider order after leaving checkout; paid/cancelled orders cannot start another charge.
- [ ] Editing a profile, address, price, or GST settings after purchase leaves the saved bill unchanged.
- [ ] Order page, browser print, downloaded PDF, and included-GST summary agree; long content and multi-page PDFs remain readable.
- [ ] Another customer cannot access the order/invoice; shop staff see only permitted shop records.
- [ ] Delivered COD receipt, cancellation, partial refund, and rejected refund display the correct separate order/payment states.

### Shop and administrator

- [ ] Shop approval, active/default variants, stock, delivery coverage, and GST setup make the intended product purchasable.
- [ ] Team search uses names/emails; existing members/owner are excluded from candidate results.
- [ ] Staff and Manager permissions differ as documented; changing a membership does not expose another shop.
- [ ] Administrator order search finds customer names, order numbers, and purchased products and opens the correct document.
- [ ] Each permitted fulfillment update appears in history/inbox and queues the configured email; repeating the current status does not create another transition event.
- [ ] A temporary email failure remains visible and retries without rolling back the completed order update.
- [ ] Password reset/change invalidates the intended prior credentials/sessions and leaves other accounts isolated.

## Troubleshooting

| Symptom | First checks | Existing behavior or follow-up |
| --- | --- | --- |
| Product missing from Shop | Shop approval, active category/product/variant, default variant, and current filters | Stock also determines availability. |
| No delivery time | Correct branch, covered postal code, active slot, delivery date, and remaining capacity | Choose another valid branch/date or configure delivery. |
| Authentication required | Current sign-in and refresh state | Protected APIs correctly return 401; the UI should guide sign-in. |
| Online payment unavailable | Razorpay key configuration and provider response category | Do not replace real credentials with sample strings; use an available method or configure the integration. |
| Taxable checkout needs state/GST settings | Owned address state, branch registration, product HSN/rate, delivery settings | Configure verified business values; do not guess a universal tax rate. |
| No GST on an old bill | Whether that order has a saved tax snapshot | Show the historical-data limitation rather than inventing backdated amounts. |
| Email pending or failed | SMTP settings and administrator Order emails history | A saved order update and successful external delivery are separate outcomes. |
| New endpoint/procedure unavailable | Running API version and published SQL schema | Publish the intended database changes and rebuild/restart the matching API. |
| Team member cannot use Shop desk | Application role, active membership, and Staff/Manager permission | Follow OPS-01; do not bypass server authorization. |

## Architecture and documentation rules

Every implementation task must follow [Architecture rules](ARCHITECTURE_RULES.md):

- Add aligned, XML-documented service/repository interfaces with their implementations.
- Use classes with public get/set properties for DTOs; preserve validation and wire compatibility.
- Keep controllers thin, bind inputs explicitly, document responses, and return the localized API envelope.
- Apply permissions and workflow conditions in services; access storage through repository interfaces and named stored procedures.
- Use the scoped unit of work for transactions, shared constants for reusable values, and catalogs for localized messages.
- Keep SQL objects focused and update the SSDT manifest when adding objects.
- Define how a new requirement preserves historical orders, access boundaries, rounding, rollback, and existing clients.
- Mark future operations as proposed in the API guide until implemented. Document any new fields, procedures, configuration, and deployment steps alongside the feature.

The implementation adds matching API, service, repository, SQL and React features. Publish the database and restart the matching API before using new screens. Existing check runners were adapted for .NET 8; no new tracked test files were added. No hosted Site or production deployment was performed.

For each completed requirement, record the implementation date, affected layers, deployment/configuration needs, verification result, and remaining limitations. Keep this guide's status table and [UI guide](../frontend/docs/UI_PAGES.md) current. Preserve the [dated project review](PROJECT_REVIEW.md) as historical evidence.

## Glossary and reference documents

| Term | Meaning in this application |
| --- | --- |
| Product / variant | Product identity and a purchasable SKU/pack with its unit price. |
| Customer order / shop order | One combined purchase and each shop's separately fulfilled part. |
| Checkout preview | Server-calculated quote; not an order or reservation. |
| Grand total | Recorded amount payable for the combined purchase. Included GST is part of this amount. |
| GSTIN | Seller registration identifier used in branch GST configuration; local format checks do not verify registration with GSTN. |
| HSN / SAC | Product and service classification fields respectively. Use the seller's verified classification. |
| Tax snapshot | Tax rates, classification, seller/supply information, and amounts saved when purchasing. |
| COD | Cash on delivery; payment collection is recorded separately after eligible delivery. |
| Payment reconciliation | Checking provider records to resolve an uncertain payment outcome. Implemented for saved Razorpay payments. |
| Idempotent checkout | Repeating the same purchase request has one effective result. Implemented with a persistent request ID in PAY-01. |
| Outbox / email queue | Messages saved with an order event and delivered later by a worker. |
| Requirement acceptance | Observable evidence that the requested behavior and its important failure cases work. |

Reference documents:

- [Windows setup and smoke checks](GETTING_STARTED.md)
- [Page map and hands-on project tour](PROJECT_TOUR.md)
- [Current frontend page/functionality guide](../frontend/docs/UI_PAGES.md)
- [API contracts and integration configuration](API_DOCUMENTATION.md)
- [Authentication and local secrets](AUTHENTICATION.md)
- [Architecture and shop boundaries](ARCHITECTURE.md)
- [Coding and database architecture rules](ARCHITECTURE_RULES.md)
- [Historical review and verification notes](PROJECT_REVIEW.md)
- [Feature roadmap and its current-status notice](FEATURE_ROADMAP.md)
