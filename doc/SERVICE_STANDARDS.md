# Service standards

Read with the [mandatory rules](AI_RULES.md). Covers the shape of a service, business rules for the marketplace, transactions, external calls and guard usage. Opening the connection and transactions is detailed in [Unit of work](UNIT_OF_WORK.md).

## Shape of a service

A service is a class in `FreshCart.Service/<Feature>`, implements an interface from `FreshCart.IService/<Feature>`, and derives from `ServiceBase`. Its primary constructor takes `ICoreServices coreServices` first (unit of work factory, configuration and mapper) and then the feature's own repositories and collaborators, each as its own interface. Never inject `IUnitOfWork`, `IMapper` or `IConfiguration` into a service: use `InitialiseUnitOfWork()`, `Mapper` and `Configuration` from the base class. Never add a feature member to `ICoreServices` or `ServiceBase`.

Every public method that touches the database:

1. opens its own unit of work first: `await using var unitOfWork = await InitialiseUnitOfWork();` (use `InitialiseUnitOfWork(IsolationLevel.Serializable)` for a write that decides on data it also changes, such as stock, payments and uniqueness checks);
2. passes `unitOfWork` as the first argument of every repository call, and to every private helper that touches the database;
3. checks business rules with `Guard` (not-found, conflicts, state) before writing;
4. for a write, wraps the work in `try { ... await unitOfWork.Save(); } catch { await unitOfWork.Rollback(); throw; }` and calls `Save()` exactly once, after every check;
5. takes new primary keys from `unitOfWork.GeneratePrimaryKey()` and passes them to the repository;
6. maps entities to DTOs with `Mapper.Map<DTOs...>(...)` and returns the DTO (see [Mapping](MAPPING.md));
7. does external work (emails, notifications to other systems, gateway calls) **after** `Save()`. A failure there is logged and never changes the committed result.

A read-only method needs no `try` and no `Save()`; disposing the unit of work rolls it back.

### Example

`FreshCart.Service/Catalog/CategoryService.cs` (shortened; read the file for the full set of methods):

```csharp
public sealed class CategoryService(ICoreServices coreServices, ICategoryRepository categories) : ServiceBase(coreServices), ICategoryService
{
    public async Task<IReadOnlyList<DTOs.Catalog.Category>> GetAllAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = await categories.GetAllAsync(unitOfWork);

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.Category>>(result);
    }

    public async Task<DTOs.Catalog.Category> GetByIdAsync(Guid categoryId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));

        return Mapper.Map<DTOs.Catalog.Category>(result);
    }

    public async Task<DTOs.Catalog.Category> UpdateAsync(Guid categoryId, DTOs.Catalog.CategoryInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));

            var category = BuildCategory(request, categoryId);
            await ValidateAsync(unitOfWork, category, categoryId);

            var result = Guard.Found(await UpdateCategoryAndReadAsync(unitOfWork, category, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.Category>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid categoryId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.Found(await categories.GetByIdAsync(unitOfWork, categoryId));

            Guard.ThrowIfNot<NotFoundAppException>(await categories.SoftDeleteAsync(unitOfWork, categoryId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    private async Task ValidateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid? currentId)
    {
        var existing = await categories.GetBySlugAsync(unitOfWork, category.Slug);
        Guard.ThrowIf<ConflictAppException>(existing is not null && existing.Id != currentId, AppErrorCodes.CategoryAlreadyExists);
    }

    private Entities.Catalog.Category BuildCategory(DTOs.Catalog.CategoryInput request, Guid id)
    {
        var entity = Mapper.Map<DTOs.Catalog.CategoryInput, Entities.Catalog.Category>(request);
        entity.Id = id;

        return entity;
    }
}
```

Notes on the example:

- The service takes `ICoreServices` and its repository; it never injects `IUnitOfWork`, `IMapper` or `IConfiguration`.
- Audit entries for API calls are written by `ApiAuditLogMiddleware` through `IAuditLogService`, not by the services.
- A notification that must be atomic with the change joins the caller's transaction instead: call the overload that takes `unitOfWork` first (for example `IOrderNotificationService.QueueAsync(unitOfWork, ...)`) before `Save()`.
- When a service method needs another service inside its transaction, that service exposes an overload with `IUnitOfWork unitOfWork` as the first parameter (see [Unit of work](UNIT_OF_WORK.md#joining-another-services-transaction)). Its public method opens its own unit of work and delegates to the overload. Never open a second unit of work for data that the first one wrote but did not commit.
- `Guard.ThrowIf<TException>`, `ThrowIfNot<TException>` and `ThrowIfNull<TException, TValue>` take the real condition and the error code; never wrap a Guard in an `if` that tests the same condition.
- A private helper that reads or writes takes `IUnitOfWork unitOfWork` as its first parameter and sits after the public members with XML documentation.
- A service uses `ServiceBase` only when it touches the database. Pure collaborators (`JwtTokenService`, `AccountEmailService`, `RazorpayGateway`, `OrderPdfRenderer`, storage and sender classes) do not derive from it.

## Rules

- A service method is one business operation: check access, check state, write, read back, map. Controllers never repeat these checks.
- Every public method takes the actor (`actorUserId`, and the caller's role when it matters) as a parameter; a service never reads HTTP context.
- Validate request shape on the request class; in the service only enforce business rules (see [Validation and errors](VALIDATION_AND_ERRORS.md)).
- Throw typed exceptions: `NotFoundAppException`, `ForbiddenAppException`, `ConflictAppException`, `ValidationAppException`, `UnauthorizedAppException`, each with an `AppErrorCodes` value. Never `throw new Exception("text")`.
- Never trust an id from the request alone: confirm the resource belongs to the caller (the customer's own order, address, wishlist, cart item; the shop the manager may manage).
- One public method does not call another public method that opens its own unit of work in the middle of a write. Put shared work in a private method, or an `IUnitOfWork`-first overload, that takes the caller's unit of work.
- After a write, read the result through a separate read procedure inside the same transaction; write procedures do not return result sets.
- Map entities to DTOs with the mapper and return DTOs; a table entity never leaves the service (the documented entity inputs in [Mapping](MAPPING.md#deliberate-exceptions) are the only exception).
- Use a service-owned helper or collaborator for calculations (`InvoiceRevisionCalculator`, `OrderPdfRenderer`); no partial classes.
- Keep private helpers after the public members, each with XML documentation.

## Shop access and roles

- Endpoint attributes carry the coarse role check. The service then checks the specific shop: owner, active member or platform administrator through `Shop_CanManage` (catalog, stock, delivery, orders) or `Shop_CanManageMemberships` (owner, Manager member or administrator).
- Application roles (`Customer`, `ShopOwner`, `ShopStaff`, `PlatformAdmin`) and shop membership roles (`Staff`, `Manager`) are separate; membership never silently promotes an account.
- Customers see only their own data. A request for another customer's resource answers `404` or `403` as the feature defines, never the data.
- Shop notes marked internal are never copied into customer-visible messages, notifications or emails.
- A management action that changes catalog, money or access is recorded in the audit log.

## Checkout, payments and money

- Prices include GST. Totals, discounts, delivery fee, tax breakdown and the grand total are computed by the server; the quote the customer saw is checked again inside the checkout transaction (`checkout_quote_changed`).
- Checkout is idempotent: a persisted request identity (`CheckoutAttempts`) is claimed before work starts; the same identity with different content is `checkout_request_changed`; a replay returns the saved outcome.
- Stock and delivery-slot capacity are rechecked and applied (inventory movements) in the same serializable transaction that creates the order, shop orders and items.
- Order items snapshot name, unit price, tax and delivery details at purchase; later catalog or tax changes never rewrite them.
- Razorpay: create the gateway order before opening the transaction or after the commit as the workflow defines; verify signatures on payment verification and on webhooks; record every webhook event once. Credentials come from `RazorpayOptions` only.
- Refunds, returns and disputes keep their own append-only history; refunds are recorded settlements, bounded by the remaining refundable amount of the original payment. Loyalty points are an append-only ledger.
- Order revisions (substitutions, actual weights) create numbered invoice revisions; originals stay downloadable.

## External calls and notifications

- Order emails are queued (`OrderEmails`) and delivered by `OrderEmailWorker` with retries. Account emails (welcome, verification, reset) are bounded immediate attempts after commit. A failed email is logged without the link or the token and never changes the API answer.
- In-app notifications are database rows written in the same unit of work as the change that causes them.
- HTTP calls (Razorpay, SMTP) never sit between a write and its `Save()`.

## Dates

Store UTC. Take the current time once per operation (services still read `DateTime.UtcNow` directly; an injected `TimeProvider` is an open item in the [migration plan](MIGRATION_PLAN.md)). Dates that mean a calendar day (delivery date, report ranges) are `DateOnly` and are reported in UTC unless the report says otherwise.

## Guard usage

`FreshCart.Common/Validation/Guard.cs` holds `Found`, `ThrowIf<TException>`, `ThrowIfNot<TException>`, `ThrowIfNull<TException, TValue>`, `IsTrue`, `IsFalse`, `NotNull`, `NotNullOrWhiteSpace`, `Positive`, `NonNegative`, `NotEmpty` and `OptionalTrimmed`. Use them for business checks that raise a typed exception; see [Validation and errors](VALIDATION_AND_ERRORS.md#guard). Never wrap a Guard in an `if` that tests the same condition. `PaymentUnavailableAppException` is thrown directly because its constructor has an extra optional parameter.

## Interfaces

- Every service has an interface in `FreshCart.IService/<Feature>`, one per file, with XML documentation on the interface and every member (`<summary>`, `<param>`, `<returns>`, `<exception>`).
- Interface methods accept and return DTOs (or primitives and paged DTO results), never response models and never entities, except the documented inputs (`IJwtTokenService.CreateToken`, `IAccountEmailService`, `ITaxService.CalculateAsync`). Overloads that join the caller's transaction take `IUnitOfWork unitOfWork` first and say so in their summary.
