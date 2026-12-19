# Pre-PR checklist

Use before handing off a change and before opening a pull request. Report failed or skipped checks honestly; an unrun check is not a pass.

## Every change

- [ ] Scope matches the request; unrelated files and other people's edits are untouched.
- [ ] The requirement and acceptance criteria are in [Requirement details](REQUIREMENT_DETAILS.md); open work is in the [implementation plan](IMPLEMENTATION_PLAN.md).
- [ ] Diff reviewed for accidental behaviour changes, secrets, connection strings, payment keys, debug output and formatting churn.
- [ ] CRLF line endings; `git diff --check` clean.
- [ ] `dotnet build FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj` and `tools/Test-CodingStandards.ps1` pass ([Build and test](BUILD_AND_TEST.md#verify-a-change)).
- [ ] Docs updated when a rule, route, payload or schema changed.
- [ ] API contracts and stored data stay compatible; order, payment, refund, invoice and loyalty history is preserved.
- [ ] API and database deployed together: a new API needs the schema from the same commit. No database was published and no data migration was run by the build.

## Controllers

- [ ] Thin action: map request to DTO, one service call, map the returned DTO to a `ResponseDTOs.Get` response, envelope response. No reference to `FreshCart.Common.Entities`.
- [ ] `try` / `catch (AppException)` / `catch (Exception)` with the base-class helpers.
- [ ] Access stated (`AllowAnonymous`, `Authorize`, role); actor from claims; no `CancellationToken`.
- [ ] `StatusCodes` constants; `[ProducesResponseType]` for each status; explicit binding sources; XML docs.

## Services

- [ ] Business rules, ownership and shop access checked in the service; ids from the request are not trusted alone.
- [ ] Derives from `ServiceBase(ICoreServices, ...)`; each public method opens its own unit of work (`InitialiseUnitOfWork()`, or `IsolationLevel.Serializable` for a write that decides on data it changes) and passes it first to every repository call and database helper; `Save()` once after every check, `Rollback()` in `catch` ([Unit of work](UNIT_OF_WORK.md)).
- [ ] New ids from `GeneratePrimaryKey()`.
- [ ] External calls (SMTP, Razorpay) outside the transaction; emails queued or sent after commit.
- [ ] Typed exceptions and `Guard`; no hard-coded text; maps through the mapper; returns DTOs, never an entity (except the documented inputs in [Mapping](MAPPING.md#deliberate-exceptions)). A service that joins another's transaction uses its `IUnitOfWork`-first overload.
- [ ] Financial snapshots untouched; refunds bounded by the refundable amount.

## Repositories

- [ ] Stateless; `IUnitOfWork unitOfWork` first parameter; `unitOfWork.Connection` and `transaction: unitOfWork.Transaction`; stored procedures only, names from `StoredProcedures.cs`, parameters one per line, no inline SQL, no cancellation token.
- [ ] XML docs on the interface.

## SQL

- [ ] One responsibility per procedure; no transaction or business message in a procedure; live-row filters (`IsDeleted`).
- [ ] New objects in their own files and in `FreshCart.Database.sqlproj`; tables follow the key, audit and soft-delete conventions.
- [ ] Seed scripts idempotent; demo data not in the production post-deployment path.
- [ ] Project builds (SSDT MSBuild); schema applied to an empty disposable database and the changed workflow checked.

## Models, validation and resources

- [ ] Request classes validated with DataAnnotations using `ValidationLimits` and `ValidationMessages`.
- [ ] New messages in `AppErrorCodes`, `Errors.en.json` and `Errors.fr.json` (same keys); validation text in both `.resx` files.
- [ ] Maps added to `ProfileMapper` (request to DTO, DTO to entity, entity to DTO, DTO to response); the API starts (`AssertConfigurationIsValid`).
- [ ] Services and repositories registered in the matching `DependencyInjection.cs`.

## Frontend

- [ ] One job per page; add, edit, delete and details in `Modal`; confirmations in `ConfirmDialog`.
- [ ] No native `<select>`; dropdowns use `Select`; dates use `DatePicker` and `DateTimePicker`.
- [ ] Saving forms are `ValidatedForm` with `errors={action.fieldErrors}`; field names match the API request.
- [ ] Empty data through `EmptyState` / `DataTable`; page data through `useResource` or `usePagedResource` so a failed load opens the error page.
- [ ] New text in `en.json` and `fr.json`; paths in `config/routes.js`.
- [ ] Mobile first: base styles for phones, `min-width` rules at 640 px and 1024 px, tokens instead of hard-coded values, 44 px touch targets, no horizontal scroll at 360 px.
- [ ] `npm --prefix FreshCart-UI run build` and `node tools/Test-Frontend.mjs` pass; the page checked at phone, tablet and desktop widths, in light and dark themes.

## Hand-off note

Record what changed, why, what you checked (commands and results), and what is still unverified.
