# Migration plan

How FreshCart moved to the DineOps-derived standards in this guide, and what is still open. New code follows the standards from day one; each open item below is a separate step with its own build and checks. Do not mix a migration step with a feature change. Preserve authorization, financial history, transaction boundaries and API contracts in every step.

## Done

- Repository restructure: `FreshCart-API` (API, business layer, data layer, common model, database project), `FreshCart-UI` (web client), `doc`, `tools`.
- Database project rebuilt for a fresh database: reference seeds and a single `PostDeployment.sql`; one-off scripts removed from the project; dummy demo data separated from production deployment (`Seed/DemoData.sql`, `tools/Initialize-FreshCartDemo.ps1`).
- **Unit of work.** Every repository is stateless, takes `IUnitOfWork unitOfWork` first, uses `unitOfWork.Connection` with `transaction: unitOfWork.Transaction`, and gets procedure names from `StoredProcedures`. Every service derives from `ServiceBase(ICoreServices, ...)`, opens its own unit of work per public method (`InitialiseUnitOfWork()` or `InitialiseUnitOfWork(IsolationLevel.Serializable)`; writes that were serializable keep it), commits with `Save()` and rolls back in `catch`. `IUnitOfWork`-first overloads exist where a service joins another's transaction (checkout attempts, coupons, loyalty, tax, order documents, order notifications, direct purchase, product reads). `BaseService`, the scoped `IUnitOfWork`, `GetConnectionAsync`, `BeginAsync` and `CommandDefinition` are gone. The unit of work is a keyed transient (`UnitOfWorkKeys.Operation`); repositories are transient; services are scoped.
- **Cancellation tokens.** Removed from controllers, services and repositories. The only ones left are the `stoppingToken` of the four background workers, the `/health/ready` timeout in `ReadinessController` and the Razorpay HTTP timeouts in `RazorpayGateway`.
- **Mapping.** Controllers map requests to DTOs and DTOs to responses; services map DTOs to entities and entities to DTOs and return DTOs; controllers do not reference entities. The deliberate entity inputs and hand-built entities are listed in [Mapping](MAPPING.md#deliberate-exceptions).
- `Guard` has `Found`, `ThrowIf<TException>`, `ThrowIfNot<TException>`, `ThrowIfNull<TException, TValue>`, `IsTrue`, `IsFalse` and the parameter checks; `PaymentUnavailableAppException` is thrown directly.
- Web client structure: `api`, `config`, `context`, `components`, `forms`, `hooks`, `layouts`, `pages`, `styles` (`tokens.css`, `global.css`, `components.css`, `pages.css`), `translations` (`en`, `fr`), `utils`; one route and one screen per management feature in a sidebar layout; modals for add, edit and details, `ConfirmDialog` for deletes. The old root CSS files are gone.
- `tools/Test-CodingStandards.ps1` enforces the mechanical rules: no records or `init`, public setters on DTOs, interface summaries, layer references, no `CancellationToken` outside the allowed files, no `GetConnectionAsync`, `BeginAsync` or `CommandDefinition` and unit-of-work-first signatures in repositories, no `CommandType.Text`, no `BaseService`, services with repositories derive from `ServiceBase`, controllers do not reference `FreshCart.Common.Entities`, SQL manifest and procedure rules, matching EN and FR catalogs, request validation and JSON compatibility.

Verified for this migration: the API project builds, the standards script passes, the frontend builds and `tools/Test-Frontend.mjs` passes. See "Runtime behaviour" below for what is not verified.

## Still open

Each row is a separate step.

| # | Open item | Where | Target |
| --- | --- | --- | --- |
| 1 | Services read the clock with `DateTime.UtcNow` (about 25 uses) | `FreshCart.Service` | Read the time once per operation through an injected `TimeProvider` |
| 2 | `GuidIdGenerator` returns `Guid.NewGuid()`; the schema defaults are `NEWSEQUENTIALID()` | `Model/FreshCart.Common/Persistence/GuidIdGenerator.cs` | Sequential GUIDs from `GeneratePrimaryKey()` for row keys; `Guid.NewGuid()` stays only for non-key tokens (JWT id, security stamp, file names) |
| 3 | Runtime behaviour of the unit-of-work migration is untested: the code builds and passes the static checks, but no workflow was run against a published database in this change | checkout, payments, refunds, returns, registration, refresh rotation | Publish a disposable database, run the demo script, `Test-Passwords.ps1` and `Test-OrderDocuments.ps1`, and walk checkout, a refund and a return; record the result |
| 4 | Most management lists return whole arrays; only products (`api/products/page`), the customer's orders, administrator order search and shop member candidates are server-paged, so the other lists are searched or sorted in the browser | management endpoints and pages | API-paged endpoints with search, sort and direction, `usePagedResource` and `Pager` |
| 5 | Not every saving form is a `ValidatedForm` with field messages from the API (for example `EnableShopDeskDialog`, the returns form, header search) | `FreshCart-UI/src/forms`, components | Every saving form migrated |
| 6 | Dropdown options for editable lists are not all served from lookup tables and endpoints: the schema has no YatraSplit-style lookup tables (there is no `Lookup` table family) | schema, API, UI | Domain lookup tables with authorized options endpoints where an editable list is needed; code-owned states stay constants |
| 7 | The client has two languages only, English and French (no Hindi or Marathi) | `translations/en.json`, `fr.json` | Add a language only with a requirement; keep the key sets identical |
| 8 | Hard-coded user-visible text may remain in older components | `FreshCart-UI/src` | Every string a translation key in both files |
| 9 | `styles/pages.css` still carries legacy page-level rules mapped to the tokens | `FreshCart-UI/src/styles` | Move what is still needed into `components.css` and delete the rest |
| 10 | AutoMapper 16.x is licensed commercially | `FreshCart.Service.csproj` | Confirm the licence decision or pin a permissively licensed release |
| 11 | Table-valued parameters are defined (`OrderItemInput`) but no repository passes sets of rows with them | `FreshCart.Repository` | Use them when a write sends several rows |
| 12 | Older SQL files mix lower-case types, inline `1`/`0` flag literals and unbracketed names | `Tables`, `Stored Procedures` | Normalise when each file is next edited ([SQL coding standards](SQL_CODING_STANDARDS.md#style)) |
| 13 | The standards script covers the .NET, SQL manifest and message rules only; it does not check the frontend (native `<select>`, hard-coded text, translation key parity), SQL style or XML documentation of classes | `tools/Test-CodingStandards.ps1` | Extend it, or add a frontend check to `tools/Test-Frontend.mjs` |
| 14 | `tools/Start-Api.ps1 -BuildOnly` passes; the full `tools/Verify-Release.ps1` (SQL build, integration scripts) has not been run on the new layout | `tools` | Run it once on a machine with Visual Studio SSDT and LocalDB; `verify.yml` calls it |
| 15 | Demo data and `tools/Initialize-FreshCartDemo.ps1` are not yet verified end to end against a published database | `Seed`, `tools` | Verify on a disposable database and record the result |
| 16 | Audit columns are `CreatedOn` / `CreatedDate` / `UpdatedOn` / `DeletedAt`; no separate local-time timestamps | all tables | Keep; any change needs an approved schema design and deployment plan |

## Deliberate differences from DineOps (not gaps)

- Existing procedure names (`Entity_Action`) and plural table names; the `Async` suffix on method names.
- Audit column names as in the existing schema (`CreatedOn`, `CreatedDate`, ...).
- Write procedures report success through `@Succeeded` rather than returning a row.
- Payment, refund, return, invoice and loyalty history are kept as snapshots and append-only records.
- Entities as inputs of `IJwtTokenService`, `IAccountEmailService` and `ITaxService`, and entities built by hand where they carry calculation logic ([Mapping](MAPPING.md#deliberate-exceptions)).
- API audit rows are written by `ApiAuditLogMiddleware`, not by each service.

## Done when

- Every row is closed or moved to the deliberate differences with a recorded decision.
- `dotnet build` of the solution, the database project build, the frontend build and `tools/Test-CodingStandards.ps1` are clean, the schema applies to an empty database, and the changed workflows are checked in a browser.
