# Mandatory implementation rules

Apply to every change under `FreshCart-API`, `FreshCart-UI` and `tools`. Read with the [guide](README.md). The code follows these rules today; the [migration plan](MIGRATION_PLAN.md) lists the few places that do not and the deliberate exceptions. `tools/Test-CodingStandards.ps1` enforces the mechanical ones.

## Layers

1. **Business logic lives in services.** Services own business rules, ownership and role checks, shop access, checkout and payment decisions, refund and return workflows, and transactions. Controllers adapt HTTP. Stored procedures read or write data only.
2. **Controllers stay thin.** Bind the request, map it to a DTO, call one service method, return the envelope. No repository calls, no business `if`s. See [API coding standards](API_CODING_STANDARDS.md).
3. **One responsibility per stored procedure.** One focused read, or one write to one table. A read that needs several tables calls several procedures from the repository; a paged list is one procedure whose rows carry the total count. No business workflows or messages in SQL. See [SQL coding standards](SQL_CODING_STANDARDS.md).
4. **No partial classes.** When a class grows, extract a focused collaborator (as `RazorpayGateway`, `OrderPdfRenderer` and `InvoiceRevisionCalculator` are).
5. **Inject feature dependencies directly.** Register a feature's own interfaces in the project's `DependencyInjection.cs`. A service takes `ICoreServices` first and its own collaborators after it; never add a feature member to `ICoreServices` or `ServiceBase`.

## Unit of work and data access

6. **The service owns the unit of work.** Services derive from `ServiceBase(ICoreServices coreServices, ...)`. Every public service method that touches the database opens its own unit of work with `await using var unitOfWork = await InitialiseUnitOfWork();` and passes it as the first argument of every repository call and of every private helper that touches the database. Repositories are stateless and take `IUnitOfWork unitOfWork` first; they never create, store, inject, commit or dispose it, and use `unitOfWork.Connection` and `transaction: unitOfWork.Transaction`. See [Unit of work](UNIT_OF_WORK.md).
7. **Writes commit explicitly.** Opening the unit of work begins the transaction. A writing method wraps its work in `try`, calls `Save()` once after every check, and calls `Rollback()` then rethrows in `catch`. A write that decides on data it also changes (stock, payments, uniqueness, token rotation) opens with `InitialiseUnitOfWork(IsolationLevel.Serializable)`. Reads do not call `Save()`; disposal ends the transaction. When a service must join another service's transaction, the other service offers an `IUnitOfWork`-first overload that never saves or rolls back.
8. **Primary keys come from the unit of work in services.** Call `unitOfWork.GeneratePrimaryKey()` for every new `Id` and pass it to repositories. Never `Guid.NewGuid()` for a row key (it is fine for non-key tokens such as a JWT id or a file name); keys are sequential comb GUIDs that SQL Server sorts in creation order.
9. **Every stored procedure name is a constant** in `FreshCart.Repository/StoredProcedures.cs` (`StoredProcedures.<Domain><Action>`). No procedure name string literals elsewhere. Repositories never contain inline SQL and always use `CommandType.StoredProcedure`.
10. **Keep external work outside the transaction.** Fetch remote data (Razorpay) before opening a transaction. Send emails, notifications and gateway calls after a successful `Save()`. A delivery failure is logged and never changes the API answer. Order emails go through the persisted queue (`OrderEmails`) and its worker.
11. **Background workers** (`OrderEmailWorker`, `PaymentReconciliationWorker`, `LoyaltyWorker`, `ProductAlertWorker`) create a scope per iteration and call service methods, each of which opens its own unit of work. They honour the host's stopping token for their own loop only.

## Database

12. **Keep the schema contract.** Each table has `Id UNIQUEIDENTIFIER` as the nonclustered primary key and `InternalId BIGINT IDENTITY` with a unique clustered constraint; foreign keys reference `Id`; named table-level constraints. Persisted tables carry `CreatedBy`, `CreatedOn`, `CreatedDate`, `UpdatedBy`, `UpdatedOn`, and soft-delete columns `IsDeleted`, `DeletedBy`, `DeletedAt`. Application rows are never hard-deleted.
13. **Filter live rows.** Every read and update filters `IsDeleted = 0`. Soft delete is an `UPDATE`. Reusable business keys use filtered unique indexes.
14. **Financial history is append-only or snapshotted.** Order items, tax, invoices and revisions (`OrderRevisions`, `OrderDocuments`), payments, refunds, the loyalty ledger and audit logs keep what was true at the time; never rewrite them to match later catalog changes.
15. **Never publish a database or run a data migration as part of a source build.** A fresh database is built from the `FreshCart.Database` project and its post-deployment seed scripts. Rehearse schema changes on a restored copy and review the deployment plan first. See [Build and test](BUILD_AND_TEST.md).
16. **Store UTC.** Read the current time once per operation and reuse it; SQL defaults use `SYSUTCDATETIME()`. Services read the clock through `ServiceBase.Clock` (an injected `TimeProvider`, `TimeProvider.System` in production): `var now = Clock.GetUtcNow().UtcDateTime;`. Never call `DateTime.UtcNow` or `DateTime.Now` in `FreshCart.Service`.

## Validation and errors

17. **Request shape is validated by DataAnnotations on the request class** with `ValidationLimits` and the `ValidationMessages` resources, not in the service. See [Validation and errors](VALIDATION_AND_ERRORS.md).
18. **Business rules are checked in services with `Guard` and the typed exceptions** (`ValidationAppException`, `ForbiddenAppException`, `NotFoundAppException`, `ConflictAppException`, `UnauthorizedAppException`).
19. **No hard-coded user-facing text.** Every API message is an `AppErrorCodes` key with English (`Errors.en.json`) and French (`Errors.fr.json`) text, resolved by `IErrorLocalizer`. Validation text lives in `ValidationMessages.resx` and `ValidationMessages.fr.resx`.
20. **No `CancellationToken` in controllers, services or repositories.** The only cancellation left is the `stoppingToken` of a `BackgroundService.ExecuteAsync`, the `/health/ready` timeout in `ReadinessController` and the Razorpay HTTP timeouts in `RazorpayGateway`. The standards script rejects any other use.

## Models and mapping

21. **Entities match tables and stay behind the service.** Entities carry table columns and read results only. Repositories take and return entities; services map entities to DTOs and return DTOs; controllers never reference `FreshCart.Common.Entities` and never return an entity.
22. **Map with AutoMapper, in this direction.** The controller maps a request (`Get`, `Post`, `Put`, `Delete`) to a DTO; the service maps the DTO to an entity and the entity back to a DTO and returns the DTO; the controller maps the DTO to a `ResponseDTOs.Get` response. All maps live in `FreshCart.Service/Mapping/ProfileMapper.cs`, are explicit, ignore service-owned or sensitive fields, and are validated at start. An entity is built by hand (not mapped) only where it needs calculation or per-field logic, and an entity is an input of an internal service only in the documented exceptions. See [Mapping](MAPPING.md).
23. **Use namespace aliases for model families, not single types**: `Entities`, `DTOs`, `PostDTOs`, `PutDTOs`, `GetDTOs`, `DeleteDTOs`, `ResponseDTOs`. Write the feature path at each use.
24. **Use constants for code-owned values** (`AppRoles`, `ShopMembershipRoles`, `OrderStatuses`, `PaymentMethods`, `PaymentStatuses`, `RefundStatuses`, `ReturnStates`, `AppErrorCodes`, `ApiRoutes`, ...); no magic strings in services or SQL. Editable dropdown values live in lookup tables, and historical financial and policy values are preserved.

## Code shape

25. **One type per file**, named after the type. Block-bodied methods; no expression-bodied members except simple property getters.
26. **XML documentation** on every interface and its members, every controller action and every private helper. Document on the interface; the implementation needs none.
27. **Private helpers after public members**, blank line between members, `_camelCase` private fields, one blank line between logical steps inside a method.
28. **Async names keep the `Async` suffix** used throughout FreshCart.
29. **Dapper and stored-procedure parameters are written one per line.**
30. **Log through `ILogger<T>`** with structured placeholders; never log passwords, tokens, refresh tokens, reset links, SMTP or Razorpay credentials, connection strings, email addresses or full request bodies.
31. **Preserve authorization.** Every endpoint states its access (`[AllowAnonymous]`, `[Authorize]`, role policy). Shop-scoped operations check the caller's access to that specific shop (owner, active member or platform administrator) in the service. A customer never reaches another customer's order, address, wishlist or invoice.

## Lists and pages

32. **One job per page; add, edit, delete and view details in a modal.** Every feature has its own route; its records open in `Modal` and deletions confirm in `ConfirmDialog`. See [Dropdowns, lists and pages](DROPDOWNS_LISTS_PAGES_DESIGN.md).
33. **Lists that can grow are paged, searched and sorted by the API** (`page`, `pageSize`, `query` or the feature's filters, `sort`, `direction`, answered as `PageResult<T>` with `totalCount`), never in the browser. Follow [How to add a paged list](API_CODING_STANDARDS.md#how-to-add-a-paged-list).

## Frontend

34. **Follow the [frontend standards](FRONTEND_STANDARDS.md):** mobile first (phone layout is the base, 640 px and 1024 px add space); design tokens; one job per page; every dropdown is the searchable `Select`; every saving form is a `ValidatedForm` showing messages under its fields; empty data shows "No data available"; a failed page load opens the error page; no hard-coded text (English, French, Hindi and Marathi).

## Completing a change

35. **Finish the scoped change:** callers, interfaces, DI, mapping, localized messages (EN, FR), frontend translations (both files), stored procedures, `StoredProcedures.cs`, database project includes, seed scripts, [requirements](REQUIREMENT_DETAILS.md) and docs. Then run the [pre-PR checklist](PRE_PR_CHECKLIST.md) and report anything you could not verify.
36. **Keep persistence boundaries entity-based:** repository interfaces and implementations use `FreshCart.Common.Entities`; service interfaces use `FreshCart.Common.Dto` types (no entity inputs remain; see [Mapping](MAPPING.md#deliberate-exceptions)).
