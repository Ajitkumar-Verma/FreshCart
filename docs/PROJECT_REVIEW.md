# FreshCart project review

Reviewed on December 2, 2026. The review compared the project guides with tracked source and exercised a basic development setup using a temporary SQL Server database.

## Findings and next steps

| Priority | Finding | Improvement |
| --- | --- | --- |
| 1 | Git tracks 1,080 files under `work/`, including compiled output and copies of `appsettings.Local.json`. It also tracks `frontend/.env.local`. Tracking these files makes local configuration easy to share by accident. | Inspect the tracked copies and history privately. Rotate any real credentials you find, then stop tracking generated builds and local-only settings. Keep a sanitized environment example for onboarding. [Local setup](GETTING_STARTED.md#2-configure-and-run-the-api) |
| 2 | Publishing to a new SQL Server database warned that two Identity unique indexes can reach 1,800 and 1,816 bytes, above the server’s 1,700-byte nonclustered index limit. Ordinary smoke-test registration passed. Inserts using large key values can fail. | Choose a key layout that fits the SQL limit and preserves uniqueness. Check existing data and test maximum-length values, duplicates, and the migration on a development copy before rolling out a schema change. [User logins](../src/DataLayer/FreshCart.Database/Tables/AspNetUserLogins.sql) · [User tokens](../src/DataLayer/FreshCart.Database/Tables/AspNetUserTokens.sql) |
| 3 | The initial review found no tracked test project or GitHub Actions workflow. An order API regression script has since been added. The frontend provides build and Storybook commands. | Add CI for API and frontend builds, then automate smoke tests using a fresh database. Start with sign-in and token refresh, access within and across shops, and checkout when stock or a delivery slot runs out. [Frontend scripts](../frontend/package.json) · [Shop access rules](ARCHITECTURE.md#7-shop-access-and-data-boundaries) |
| 4 | The API targets .NET 8, which reached end of support on November 10, 2026. API startup also has no application-level health endpoint or rate limiter. | Upgrade the application and verify dependency compatibility. Before public deployment, define health checks and request limiting at the API or gateway, and verify which controls the hosting environment already provides. [API target](../src/FreshCart.Api/FreshCart.Api.csproj) · [API startup](../src/FreshCart.Api/Program.cs) · [Microsoft support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) |
| 5 | The README pointed to old project paths and a missing guide. The architecture guide described an older catalog-only API. | Keep the corrected setup guide and feature references current when a route, configuration key, or workflow changes. [README](../README.md) · [API reference](API_DOCUMENTATION.md) · [Windows setup](GETTING_STARTED.md) |

## Verification results

| Check | Result |
| --- | --- |
| API build | Passed with `dotnet build src/FreshCart.Api/FreshCart.Api.csproj --no-restore -m:1`. Two `NU1900` warnings reported that NuGet vulnerability data was inaccessible in the build environment. |
| Frontend production build | Passed with Vite’s runner config loader and a temporary output directory. The default config loader tried to write to the frontend dependency directory, where this session had read access. |
| SSDT build and database publish | Built the SQL project with Visual Studio MSBuild and published the DACPAC to a newly created LocalDB database. The publish succeeded with the two index-size warnings above. |
| Startup and catalog | Swagger and the Vite homepage returned HTTP 200. The public catalog returned HTTP 200 with an empty list and the expected frontend CORS origin. |
| Authentication | A request for the profile without a token returned HTTP 401. Customer registration, sign-in, authorized profile access, and refresh token rotation passed against the local API. |

The smoke checks used HTTP requests and a temporary LocalDB database that was removed afterward. Interactive browser sign-in, inventory and checkout scenarios, Razorpay, refund settlement, and SMTP delivery were outside those initial checks. The order implementation follow-up below records the expanded coverage.

## Order API follow-up — December 3, 2026

Implemented checkout preview, historical customer and shipment snapshots, invoice JSON and downloadable PDF, order timelines, and transactional inbox/email queues. The API follows the controller → service interface → repository interface → stored procedure structure. SMTP sends occur after the claim transaction commits.

The implementation also fixes these issues:

- Shop operators could receive other shops' details from a shared customer order. They now receive only the shops they can manage, with explicitly scoped totals and no customer-wide purchase document.
- Cancellation could replace an already paid payment status with cancelled. Paid records now remain available for refund processing.
- Repeating the current shipment status could create another notification. Repeated requests now return the existing state without another event.
- A pooled SQL connection could retain checkout's serializable isolation and prevent the email queue's READPAST claim. Claims now run in an explicit read-committed transaction.
- Notification text was embedded in service code. English/French templates and status labels now live in the resource catalogs.

The API build and isolated LocalDB regression passed. The regression covers two-shop checkout and percentage discounts, preview without order creation, historical address preservation, customer/shop access boundaries, PDF downloads, valid and invalid status updates, duplicate suppression, cancellation of paid orders, partial refund settlement, inbox creation, SMTP retry after a temporary failure, and older orders without snapshots. A three-page invoice with long product names was rendered and visually checked for wrapping, repeated table headings, page numbers, and totals. The test database and local helper processes were removed afterward. This is simulated SMTP and payment test data; live gateway payment collection and actual mail-provider delivery remain deployment checks. The final API build retained one NU1900 warning because vulnerability data was inaccessible.

Remaining frontend work includes invoice download/print actions, displaying the document and shipment details, and notification views. The Coupons panel currently labels API discount type 0 as fixed and 1 as percentage; the API contract is 0 for percentage and 1 for fixed. Correct those UI labels before relying on that panel to configure discounts. Seller tax details, billing addresses, tracking references, account recovery screens, and the other features in the [roadmap](FEATURE_ROADMAP.md) remain separate work. The earlier repository, index-size, CI, and framework-support findings remain open.

## Password management follow-up — December 3, 2026

Added forgot-password, reset-password, and authenticated change-password APIs using service/repository interfaces and focused stored procedures. Recovery tokens are encrypted, expire after 30 minutes, and bind to the account and credential version. Password changes invalidate outstanding recovery links and access tokens and revoke refresh sessions transactionally. Reset requests use a generic response for known and unknown addresses. English/French messages and per-endpoint request limits are included.

API and SQL builds passed. The disposable database/SMTP regression verified emailed reset links, wrong current passwords, weak and unchanged passwords, wrong-account and tampered reset tokens, replay rejection, revocation of multiple access/refresh sessions, isolation of another account, sign-in with the new password, and request limits. Token expiry is enforced by the framework time-limited protector; the regression does not wait 30 minutes. See [authentication](AUTHENTICATION.md#forgot-reset-and-change-password) for configuration and operational requirements. Frontend password screens, persistent/shared Data Protection keys for the deployment, and live mail-provider verification remain integration work.
## Coding-standard refactor — December 3, 2026

Replaced all 18 record declarations in the active backend with classes using public get/set properties, including auth requests, administrator models, checkout/PDF DTOs, notification status arguments, gateway results, and private reset/checkout data holders. `UserAccount`, API envelopes, and user-deletion responses now expose setters as well. Existing request annotations moved to properties; JSON names, validation limits, and public routes are preserved. Mutable account models now receive their password hash directly rather than being copied into a second instance.

Moved `RazorpayOrder` into its own Common model file, documented missing interface methods, expanded 120 Dapper parameter objects, and centralized shared delivery, HTTP response, password-protection, email-retry, and notification-key values. Repository changes were checked against the prior revision and change formatting only. Invoice labels now come from the English/French resource catalogs; PDF output retains its existing English language behavior.

The standards check passed across 292 active C# files. It also checked SQL object filenames/project manifests, English/French resource-key parity, payment labels, required/length validation on mutable request properties, and JSON round trips. The API build passed with the existing NU1900 vulnerability-feed access warning. The password and order API regressions exercise validation, authentication, Dapper model mapping, invoices and notification behavior after the refactor. See [architecture rules](ARCHITECTURE_RULES.md#checking-these-conventions) for the commands and the limits of automated checking.
## December 4 requirements implementation follow-up

The application targets .NET 10 and now has health/readiness, release automation, persistent checkout recovery, signed payment events/polling, manual tracking, configured returns/history, refund progress, email/session controls, pagination, thresholds, CSV exports and private support/files. API/SQL/frontend builds, 413-file standards checks, package audits and disposable workflow regressions passed. Existing password/order-document regressions passed. See [implementation evidence](REQUIREMENTS_IMPLEMENTATION.md).

Identity natural-key index-width findings remain confirmed; no truncation or uniqueness migration was applied. There are still 1,081 tracked generated/local-configuration files. Privately review/untrack copies and handle any real credential exposure before public release. Strict verification reports the count without reading values. Hosted CI, production migration and live gateway/email certification were not performed.

## Visual Studio compatibility correction — December 4

After the owner requested .NET 8, all application targets, framework-specific dependencies, existing check-runner paths and CI setup were changed to net8.0. This supersedes the earlier .NET 10 runtime selection while preserving the implemented application features. Visual Studio 2022 17.13 is the installed IDE. .NET 8 is out of support as of November 10, 2026; a supported-runtime upgrade remains a future deployment task.

Retarget verification passed using installed Visual Studio MSBuild and the standalone SDK: all six projects produced net8.0 outputs. Coding standards (413 files), password/order-document regressions, payment recovery, shipment/return/refund/support access boundaries, verification/session controls and GST-inclusive snapshots/PDF checks passed. No application feature or database schema changes were required for retargeting.
