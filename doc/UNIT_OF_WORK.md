# Unit of work

How a service opens the database connection, runs repositories inside one transaction, commits or rolls back, and creates primary keys. This is the design the code implements; it follows DineOps' `UnitOfWork`.

## The interface

`FreshCart.Common/Persistence/IUnitOfWork.cs`:

| Member | Purpose |
| --- | --- |
| `Connection` | The open `DbConnection` |
| `Transaction` | The active `DbTransaction`; null after `Save` or `Rollback` |
| `TransactionId` | Identifies the transaction in logs |
| `Initialise(connectionString, transactionId)` | Opens the connection and begins a read-committed transaction |
| `Initialise(connectionString, transactionId, isolationLevel)` | The same at a given isolation level |
| `Save()` | Commits the transaction; throws when none is active |
| `Rollback()` | Rolls the transaction back; does nothing when none is active |
| `GeneratePrimaryKey()` | A new GUID for a row, without database access |

There are no cancellation tokens, no `GetConnectionAsync` and no separate `BeginAsync`: `Initialise` opens the connection and begins the transaction in one step, and a second `Initialise` on a unit of work with an active transaction throws.

`FreshCart.Repository/Persistence/UnitOfWork.cs` implements it with `Microsoft.Data.SqlClient` through `IDbConnectionFactory`. Disposal (`await using`) rolls back anything not saved and closes the connection. `GeneratePrimaryKey` calls `IIdGenerator`; `GuidIdGenerator` returns comb-style sequential GUIDs: ten random bytes followed by a six-byte big-endian millisecond timestamp, which SQL Server compares first, so keys sort in creation order like `NEWSEQUENTIALID()` and time never goes backwards inside a process (`Guid.CreateVersion7()` is not used because SQL Server orders its time bytes last). The timestamp comes from the registered `TimeProvider`.

## Registration

`AddFreshCartRepositories(connectionString)` registers `IUnitOfWork` as a **keyed transient**: `services.AddKeyedTransient<IUnitOfWork, UnitOfWork>(UnitOfWorkKeys.Operation)`. Nothing injects `IUnitOfWork` by constructor. Repositories are `AddTransient` and stateless; services are `AddScoped`; `ICoreServices` (`CoreServices`) is `AddTransient`.

`ICoreServices` hands a service what every service needs: `CreateUnitOfWork()` (resolves a fresh keyed unit of work on every call), `Configuration` and `Mapper`. `ServiceBase(ICoreServices coreServices)` exposes them as `Mapper` and `Configuration` and offers:

- `InitialiseUnitOfWork()` reads `ConnectionStrings:FreshCart`, creates a unit of work, and initialises it (read committed) with a new transaction id;
- `InitialiseUnitOfWork(IsolationLevel)` does the same at a stricter level.

## Lifecycle of a service method

```csharp
public async Task<DTOs.Catalog.Category> UpdateAsync(Guid categoryId, DTOs.Catalog.CategoryInput request, Guid actorUserId)
{
    await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
    try
    {
        Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));
        ...
        await unitOfWork.Save();

        return Mapper.Map<DTOs.Catalog.Category>(result);
    }
    catch
    {
        await unitOfWork.Rollback();
        throw;
    }
}
```

- Every public method that reads or writes opens its own unit of work and passes it as the first argument of every repository call and of every private helper that touches the database. Repositories never inject, store, create, commit or dispose it.
- A writing method calls `Save()` once, after every check, and `Rollback()` then rethrows in `catch`. A read needs no `try` and no `Save()`; disposal rolls the read-only transaction back.
- New row keys come from `unitOfWork.GeneratePrimaryKey()` in the service and are passed to the repository.
- No HTTP call, email, gateway call or file work between `InitialiseUnitOfWork` and `Save`. Fetch remote data first; send notifications and call the payment gateway after the commit; a failure there is logged and never changes the committed result.
- Read back the written row through a separate read procedure inside the same transaction, then map it to a DTO after `Save`.
- Audit rows for API calls are written by `ApiAuditLogMiddleware` through `IAuditLogService.RecordAsync`, which opens and commits its own unit of work after the request; services do not write them.

## Joining another service's transaction

When a workflow needs another service's work to commit or roll back with its own (checkout using coupons, loyalty, tax, order documents and order notifications; order revisions reading products), that service exposes an overload that takes `IUnitOfWork unitOfWork` first (for example on `ICheckoutAttemptService`, `ICouponService`, `ILoyaltyService`, `ITaxService`, `IOrderNotificationService`, `IOrderDocumentService`, `IDirectPurchaseService`, `IProductService`). Rules:

- The overload uses the caller's unit of work and never calls `Save`, `Rollback` or `InitialiseUnitOfWork`.
- The service's own public method (without the unit of work) opens a unit of work and delegates to the overload.
- Never open a second unit of work for data the first one has written but not committed; it would not see it, and it can deadlock on the same rows.
- A public method that opens its own unit of work is called only before the caller's first write or after the caller's `Save`.

## Isolation

The default is read committed. Use `InitialiseUnitOfWork(IsolationLevel.Serializable)` for writes that decide on data they also change: checkout, stock reservation and adjustments, payment application, account registration, refresh-token rotation, uniqueness checks such as category slugs. Writes that were serializable before the unit-of-work migration keep it. Keep such transactions short and free of external calls. The isolation level is chosen in the service that owns the workflow, never in a repository.

## Deadlock retry

Serializable transactions can be chosen as a deadlock victim (SQL error 1205); SQL Server has then rolled the whole transaction back. `CheckoutCoreAsync` repeats the order transaction, with a new unit of work each time, up to four attempts with a short jittered back-off, when `DatabaseErrors.IsDeadlockVictim(exception)` is true. Repeat only while nothing outside the database has happened (no gateway call, email or file work: the checkout stops retrying once an external call was attempted), and never after `Save`. The first defence is lock order, not the retry: a serializable workflow takes its contended row lock (for checkout, the shop's loyalty row, in shop order) before it reads ranges another request will write.

## Background workers

`OrderEmailWorker`, `PaymentReconciliationWorker`, `LoyaltyWorker` and `ProductAlertWorker` are `BackgroundService`s that create a service scope per iteration and call scoped service methods; each method opens its own unit of work. The workers' `stoppingToken` is the host's, used for their own loop and delay only.
