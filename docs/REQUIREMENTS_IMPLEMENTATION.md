# Requirements implementation — December 4, 2026

This record accompanies [Application requirements and workflows](APPLICATION_REQUIREMENTS.md), the [API reference](API_DOCUMENTATION.md), and the [UI guide](../frontend/docs/UI_PAGES.md). It describes implemented source and remaining deployment work.

## What you can use

| Where | New behavior |
| --- | --- |
| Checkout / Buy now | Persistent purchase identity, safe retries and previous-checkout recovery after a lost response. Buy now preserves the cart. |
| Orders | Search/filter/page through purchases, continue an existing payment, view refunds, request eligible returns and contact support. |
| Purchase document | Manual tracking beside each shipment. Saved customer, item, discount and GST amounts remain preserved; existing PDF download/printing remains available. |
| Profile | Verification-email request/status, active sign-ins, end another session or sign out all other sessions. |
| Setup readiness | Database/schema, integration availability and shop setup checks. Administrators also see the confirmed Identity index-width finding. No secrets are returned. |
| Team | Named/email search with pages and separate application-role eligibility and membership guidance. Membership never silently promotes an account. |
| Shop orders | Courier name, tracking reference/link, delivery exception and confirmation. Confirmation is accepted only after Delivered. |
| Returns | Owner/Manager configures eligible products, return window, rules and collection instructions. Operators review requests and record goods received. |
| Customer support | Reply to cases explicitly assigned to this shop’s shipment and download permitted private files. |
| Inventory / Sales reports | Branch-item thresholds, active low-stock conditions and scoped CSV exports. Branch names, UTC dates and currencies identify the data. |
| Admin customer orders | Paginated order/customer/product search, whole-order support and purchase documents. |

## Payments and duplicate protection

Send a fresh UUID `requestId` for a new purchase; preserve it when retrying that purchase. Both cart and direct checkout accept it. An identical completed request returns the original order. A changed payload or quote cannot silently reuse it. Omitting it retains legacy compatibility without cross-request replay protection.

A durable attempt is claimed before the purchase transaction. The order, stock, coupon usage, document, notification queue and completed attempt commit together. Concurrent retries cannot deduct stock twice. An uncertain provider create response is looked up by its stable receipt on retry; it is never blindly created again.

Continue payment checks the owned saved order and provider first. Callback confirmation requires both its signature and a matching captured provider payment. Webhooks verify the exact raw bytes using a separate secret and persist event identity/hash. Duplicate and late events retain paid/refunded states. Actual late capture after cancellation records the money without reopening fulfillment. A background worker checks pending saved payments in bounded batches. Refund transfers remain externally processed and administratively recorded.

## Returns and support

Returns start disabled. Each shop must explicitly configure a window, eligible products, rules and collection instructions. Eligibility uses the delivered shipment and current policy at request time; purchase-time policy snapshots are not added in this change. Non-rejected requests reserve quantities so repeated requests cannot exceed the purchase.

Estimated refunds use the saved discounted item value, exclude delivery, and respect remaining item/shipment and captured-payment amounts. Received goods can create a pending refund reservation. A return never settles money, changes the original bill or automatically restocks goods. History preserves each physical/financial transition, actor, time and review note. Refund history shows the financial outcome separately.

```mermaid
flowchart LR
    Policy[Shop enables explicit policy] --> Eligible[Delivered item within window]
    Eligible --> Requested[Customer requests purchased quantity]
    Requested --> Approved[Shop approves]
    Requested --> Rejected[Shop rejects with reason]
    Approved --> Received[Goods received]
    Received --> Pending[Pending refund reservation]
    Pending --> Settlement[Administrator records external settlement]
    Settlement --> History[Customer sees refund outcome]
```

Whole-order support cases are for the customer and platform support. Shop staff can access only cases assigned to their shipment. Messages preserve author name/role/time. Closed cases must be reopened before replies or files. PNG, JPEG and PDF attachments are private database content, signature-checked, with authorized attachment downloads and no-store headers. Limits: 5 MiB per file, 10 files and 25 MiB per case. Upload follows saving a reply; an upload failure does not erase that reply. Signature validation is not an antivirus service.

## Runtime and settings

Application projects now target .NET 8. Authentication is pinned to 8.0.34 and patched cryptography to 8.0.2; React/React DOM are pinned to the existing lockfile version, 19.3.1. Backend and production npm advisory checks reported zero known vulnerabilities. See [Microsoft’s support policy](https://dotnet.microsoft.com/en-us/platform/support/policy).

Install .NET 8 SDK/runtime, PowerShell 7.4+, Node.js 24+, and Visual Studio MSBuild with SSDT. The application was retargeted to .NET 8 at the project owner’s request for compatibility with the installed Visual Studio 2022 version 17.13. The installed standalone SDK can build this target; .NET 10 is no longer required.

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings__FreshCart` | Required database connection. The machine-specific checked-in default has been removed; use User Secrets/environment settings. |
| `Razorpay__KeyId`, `Razorpay__KeySecret` | Matching gateway credentials. |
| `Razorpay__WebhookSecret` | Separate HMAC secret. Register POST `/api/payments/razorpay/webhook` for `payment.captured` and `order.paid`. |
| `EmailVerification__VerifyUrl` | Trusted absolute frontend HTTP(S) URL without query, fragment or credentials. The link opens the verification screen. |
| `EmailVerification__Language` | `en` or `fr`; tickets expire after one hour. |
| `DataProtection__KeyDirectory` | Protected durable key ring outside source control; share it between API replicas. Restrict filesystem access and protect keys at rest through the hosting platform. |
| `Smtp__*`, `PasswordRecovery__ResetUrl` | Existing email and password-recovery configuration. |

Verification fails after use, expiry, email changes (including changing away and back), or password changes. Every protected request checks the new signed `session_id` against a persisted active family and the existing security stamp. Revocation ends outstanding access and refresh tokens. Old access tokens renew using a valid refresh token or require sign-in again. Verification reports ownership; unverified customers can still shop.

## Apply the update

1. Back up the intended database. Build SSDT and review the deployment report/script against that database before publishing. New tables cover checkout/event identity, tracking, returns/history and support; payment/user columns and focused procedures also change.
2. Configure the database, gateway/webhook, email links and durable key storage. Private local configuration is no longer copied into build/publish output.
3. Build/restart the matching .NET 8 API and restart/refresh the frontend. The user API on port 5089 was not stopped or restarted by this implementation.
4. Use Setup readiness and disposable accounts. Verify real gateway/webhook/email delivery separately from local fixtures.
5. Configure each shop’s policies. Prices already include GST; reconcile the order summary, browser print and PDF without adding it twice.

From the repository root:

```powershell
./src/scripts/Verify-Release.ps1 -Integration -AuditPackages
# Also require repository hygiene before public release:
./src/scripts/Verify-Release.ps1 -StrictRepository
```

Supply `-DotnetExecutable`, `-MSBuild`, `-SqlPackage` or `-FrontendPath` for different tool locations. Integration checks create/drop their own databases and stop only their own helpers. The GitHub workflow runs builds, existing standards/password/order checks and package audits; it has not been executed on a hosted runner from this session.

## Verification and remaining work

Local API, SQL and frontend builds and coding standards passed. Disposable LocalDB/payment/SMTP checks passed for concurrent checkout/replay, receipt recovery, signed duplicate/late events, background capture, refund preservation, readiness permissions, pagination/ownership, stock alerts, tracking, return limits/history/refunds, private support/files, exact shop coupon reporting, email binding/reuse and immediate session revocation. Existing password and order-document/PDF/email regressions passed. No new tracked test files were added; existing runners accept isolated assembly paths and .NET 8 outputs.

ENG-02 Identity index-width repair is implemented: provider names are nvarchar(128), external keys/token names remain nvarchar(450), and natural unique indexes declare 1,156/1,172 bytes. The focused transactional migration audits lengths, refuses unsafe data without truncation and preserves uniqueness. On December 6, 2026 the configured development database was backed up, migrated and its readiness check passed. Other deployments must apply the migration separately after backup. The previously reported tracked generated/local-configuration finding remains a separate release task; privately review the current tracked files and any exposed credentials before public release.

TAX-01 is deferred by the chosen scope: retain purchase invoices and saved GST breakdowns. Statutory seller numbering, tax credit notes, e-invoicing, carrier APIs and automatic provider refunds require separately agreed accounting/provider requirements. No production deployment or live-provider certification was performed.

## Visual Studio compatibility correction

All six application projects target net8.0. Existing feature code and database contracts are unchanged by this correction. The setup, release workflow and existing check runners now use .NET 8. From src, use `./scripts/Start-Api.ps1 -BuildOnly` to build, or `./scripts/Start-Api.ps1` to build and run with the existing development settings. The standalone helper detects the target and installed SDK; it does not install software or stop an existing API.

.NET 8 reached end of support on November 10, 2026. It is retained here by explicit owner choice for IDE compatibility; a supported-runtime upgrade remains a future deployment task. See the linked Microsoft support policy.

The .NET 8 correction was verified with both the installed standalone SDK and Visual Studio 2022 17.13 MSBuild. Builds completed without warnings/errors. The 413-file standards check, existing password/order-document checks, and disposable checkout/payment/tracking/returns/support/session/GST/PDF workflows passed on .NET 8. The selected NuGet package audit reported no known vulnerabilities.


## Marketplace UI refactor and selected cart purchase

See [UI workflow guide](UI_WORKFLOW_GUIDE.md) for the page map, workflow diagram, component ownership and selected-cart contract. The storefront now has a search header, live cart count, unread notification badge, product cards/gallery, a separate selectable cart, checkout, order details, invoice preview and print summary. Reusable tables, row menus, modal editors and confirmations replace the main resource-management inline forms. API errors use five-second bottom-left messages, including inside dialogs. Existing specialized readiness, tax, reporting and service workflows remain available.

The backend accepts explicit owned cart variants, scopes preview/discounts to them, includes selection in idempotency and removes only purchased lines. A missing selection retains legacy whole-cart behavior. Current product IDs/images are read metadata; historical financial and GST snapshots remain authoritative. No new tracked test files were added.


## Readable details, stable grids and separate editing pages

Implemented the shared rules in [frontend architecture and design](FRONTEND_ARCHITECTURE_RULES.md): named details without technical IDs/internal flags; fixed-width full-screen grids and stable scrollbar gutters; right-side Create actions; shared 40px buttons; filter popups that close on Apply and retain values until Reset/refresh; outside-click account dismissal; compact eight-product laptop catalogs; separate wishlist pages and product-management sections; pagination spacing; and the forest/leaf produce palette. Catalog search now supports description, shop, category and SKU as well as product names, and paged results include image/name metadata. An authorized managed catalog retains inactive products. Audit data supplies readable actor and record names.
