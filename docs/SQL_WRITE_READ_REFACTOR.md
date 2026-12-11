# Direct Unit of Work and separate procedure workflows

Updated 12 December 2026. This guide records the persistence refactor; it does not mark unrelated product roadmap features complete.

## Connection and lifetime

`BaseService.InitialiseUnitOfWork(cancellationToken)` reads only `ConnectionStrings:FreshCart` and initializes the injected scoped `IUnitOfWork`. No organisation identifier is accepted. Controller-facing business service methods await initialization; readiness initialization stays inside its infrastructure-error handler.

Services and repositories share the same scoped instance. ASP.NET or the background-job scope disposes it. Do not put `await using` around that injected instance in each service method: a nested method would dispose the caller's connection and transaction. A standalone caller that creates its own instance may use `await using`.

Repositories directly await `unitOfWork.GetConnectionAsync(cancellationToken)` and pass `unitOfWork.Transaction` into every Dapper command. The former connection and transaction callback extensions have been removed. The common write executor only builds a single procedure command and reads its output flag; it does not start or finish transactions.

## Transaction ownership

Services call `BeginAsync`, `Save`, and `Rollback` explicitly. A workflow records whether it started the transaction. Only that owner commits or rolls back; a nested operation joins the existing transaction and propagates failure to its owner. Reads outside a transaction remain supported. Cancellation must not prevent rollback.

Separate write/read workflows retain Serializable isolation when they own the transaction. Email claims retain the caller's explicit ReadCommitted transaction, required for their existing READPAST locking. A helper must not silently change the isolation of a joined transaction.

`Connection` throws before initialization and after disposal. Repeated initialization with the same connection string is idempotent, while changing database within an initialized scope is rejected. `TransactionId` is populated during a transaction and cleared after completion/disposal. Connection strings are never logged.

## Primary keys

`unitOfWork.GeneratePrimaryKey()` delegates through the shared generator to `Guid.NewGuid()`. There is no custom timestamp, byte layout, or sequence algorithm. Generate a new row ID in the service and pass it to the repository/procedure; do not reuse a foreign key as an independent row ID. Authentication secrets continue to use their existing security mechanisms.

## Write and read contracts

The current SQL project contains 289 procedures: 141 write procedures and 148 readers. All write procedures contain one write to one table, with no returned SELECT result set, OUTPUT row set, or MERGE. Atomic EXISTS/locking checks, assignment reads, and INSERT source queries remain inside commands where required for correctness.

67 write procedures expose `@Succeeded BIT OUTPUT` for their conditional outcome. Initialize this flag to zero before any early-return guard. The repository supplies a false input/output value, executes the command, and returns the flag. Simple completion-only commands remain completion-only.

Where the API needs the updated entity, its service performs the write and separate authorized read in the same transaction, then applies `Guard.Found` before committing. Do not add a read when the service already has the required ID or needs only completion. Existing ownership, capacity, inventory, idempotency, and affected-row checks remain in place.

Added dedicated readers:

- `Notification_GetById`
- `OrderDispute_GetById`
- `ReviewReport_GetById`
- `OrderEmail_GetClaimed`
- `Auth_UserRoleGet`

The former role MERGE is split into `Auth_UserRoleGet`, the insert-only `Auth_UserRoleCreate`, and update-only `Auth_UserRoleRestore`. New assignments get independent generated IDs; restoring an assignment preserves its existing ID. Services coordinate those steps within the shared transaction.

The central `StoredProcedure.cs` catalog contains all 289 procedure names. SQL definitions stay in separate files. Identity-index maintenance and legacy-object cleanup use focused include files; the index orchestrator retains its shared transaction so either table's failed audit rolls back both alterations.

## Mapping compatibility

All mappings remain in the single `ProfileMapper`. `AllowNullCollections = true` preserves the difference between an omitted cart selection and an explicitly empty selection. Existing routes, response envelopes, and public JSON shapes remain unchanged by this persistence refactor.

## Release and validation

Review and publish the SQL deployment plan together with the matching API in a maintenance window. Old callers expecting write procedures to return rows are incompatible with the new output/completion contracts. Focused deployment helpers load those same canonical procedure definitions. This source change does not migrate an existing installation.

Verification performed during the refactor includes API compilation, SSDT compilation, SQL syntax/command audits, repository parameter checks, and disposable LocalDB workflows. The API checks cover role creation/restoration/idempotency, early-return flags, checkout preview and discounts, snapshots/PDFs, access isolation, status events, cancellations, refunds, local SMTP retries, and legacy fallback. Migration checks cover failed-audit rollback, repeat execution, preserved IDs/uniqueness, and focused legacy cleanup. Email checks use local capture only.

No permanent test files were added, no external emails were sent, and no existing application database was migrated. Temporary verification scripts and fixtures are removed after validation.

### Final checks

- API build: zero warnings and errors after simplifying GeneratePrimaryKey to Guid.NewGuid.
- Source audit: 818 active C# files; 201 initialized controller-facing methods across 39 service implementations; one class per file, matching filenames, CRLF, block-bodied named methods and interface/controller XML parameter/return documentation.
- SQL audit: 141 write procedures contain one write and no returned row sets; 289 catalog entries match the SQL project. 284 explicit repository parameter contracts were checked, including all 67 output-flag commands; five dynamic read builders were inspected separately.
- Actual CategoryService verification against connection-scoped SQL temporary tables passed commit, post-write not-found/cancellation/conflict rollback, joined transaction ownership/isolation, initialization and disposal checks. Mapping configuration validated/compiled and preserved null/empty selections. 20,000 concurrently generated GUIDs were nonempty and distinct; no ordering guarantee is required.
- The identity migration was verified on a disposable database for atomic failed-audit rollback, idempotency, unchanged row IDs and unique constraints. Legacy cleanup includes were also verified there. No migration was applied to an existing installation.
