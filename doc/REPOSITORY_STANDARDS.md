# Repository standards

Read with the [mandatory rules](AI_RULES.md) and [Unit of work](UNIT_OF_WORK.md). Repositories are the only code that talks to SQL Server, through Dapper and stored procedures. Every repository follows the example below.

## Rules

1. **One class per file**, in `FreshCart.Repository/<Feature>`, implementing an interface in `FreshCart.IRepository/<Feature>`. The class is stateless and has no constructor-injected unit of work.
2. **The unit of work is the first parameter of every method.** The service opens it (`InitialiseUnitOfWork`) and passes it in. A repository never creates, stores, injects, commits or rolls back a unit of work, and never calls `GeneratePrimaryKey()`; the service generates keys and passes them in.
3. **Use the unit of work's open connection and transaction on every command:** `unitOfWork.Connection` and `transaction: unitOfWork.Transaction`. Never `GetConnectionAsync`, never `CommandDefinition`.
4. **Always `CommandType.StoredProcedure`.** No inline SQL, no `CommandType.Text`; the standards script rejects it.
5. **Procedure names come from the `StoredProcedures` catalog** (`FreshCart.Repository/StoredProcedures.cs`). No string literals.
6. **Parameters are written one per line** in an anonymous object, in this order inside the call: procedure name, parameter object, `transaction:`, `commandType:` (each on its own line). Never build SQL or parameter names from strings.
7. **No `CancellationToken`** on repository methods or in their Dapper calls.
8. **Entities in, entities out.** A repository takes and returns entities and primitive values. It never returns a response model, maps to a DTO or contains a business rule.
9. **One method, one procedure** (one focused read returning one result set, or one write to one table). A read that needs several tables, or a count beside a page, calls several procedures from the repository method.
10. **Writes that must report whether they happened** use `StoredProcedureExecution.ExecuteAsync(unitOfWork, procedure, parameters)`, which returns the `@Succeeded` output as a `bool`. The service turns `false` into the right typed exception.
11. **Sets of rows are table-valued parameters** when a write sends several rows: user-defined table types live in the database project (`OrderItemInput`). No repository passes one yet; see the [migration plan](MIGRATION_PLAN.md).
12. **Keep the `Async` suffix** on method names (`GetAsync`, `CreateAsync`); one convention per codebase.
13. **XML documentation on the interface members** (`<summary>`, `<param>`, `<returns>`), including `<param name="unitOfWork">`. The implementation needs none.
14. **Do not log in repositories**, and never catch exceptions in them.

## Example

`FreshCart.IRepository/Catalog/ICategoryRepository.cs` (members documented with `<summary>`, `<param name="unitOfWork">`, other `<param>` and `<returns>`):

```csharp
public interface ICategoryRepository
{
    /// <summary>Reads every active category.</summary>
    /// <param name="unitOfWork">The open connection and transaction of the service operation.</param>
    /// <returns>The categories, empty when there are none.</returns>
    Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(IUnitOfWork unitOfWork);

    /// <summary>Reads one active category, or null when it does not exist.</summary>
    Task<Entities.Catalog.Category?> GetByIdAsync(IUnitOfWork unitOfWork, Guid categoryId);

    /// <summary>Creates a category with the key the service generated.</summary>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId);

    /// <summary>Soft-deletes a category.</summary>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid categoryId, Guid actorUserId);
}
```

`FreshCart.Repository/Catalog/CategoryRepository.cs`:

```csharp
public class CategoryRepository : ICategoryRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.Category>> GetAllAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetAll,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Catalog.Category?> GetByIdAsync(IUnitOfWork unitOfWork, Guid categoryId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.Category>(
            StoredProcedures.CatalogCategoryGetById,
            new
            {
                CategoryId = categoryId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Catalog.Category category, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogCategoryCreate,
            new
            {
                category.Id,
                category.ParentCategoryId,
                category.Name,
                category.Slug,
                category.IsActive,
                category.SortOrder,
                CreatedBy = actorUserId
            }
        );
    }
}
```

Reads pass `transaction:` and `commandType:` themselves; writes that report success go through `StoredProcedureExecution.ExecuteAsync`, which adds the `@Succeeded` output and the same transaction. A joined read maps onto a parent with children with Dapper's multi-mapping overload and the same `transaction:` and `commandType:` lines.

How a service uses it is shown in [Service standards](SERVICE_STANDARDS.md#example): the service opens the unit of work, generates the key, passes the unit of work first, calls `Save()` once and returns a DTO.

## Stored procedure catalog

`FreshCart.Repository/StoredProcedures.cs` is one `public static class StoredProcedures` of `public const string` values grouped by domain with a comment per group (Auth, Account Security, Auditing, Catalog, Marketplace, Shopping, Orders, Payments and purchase reliability, Returns, Support, Reports, Tax, Loyalty, Product alerts, System). A constant is named `<Domain><Entity><Action>` and its value is the database name `dbo.<Entity>_<Action>`:

```csharp
public const string CatalogCategoryGetAll = "dbo.Category_GetAll";
```

When you add a procedure: add its file and `.sqlproj` entry, then the constant, then the repository method. A constant with no procedure, or a procedure with no constant, is a defect.

## Table-valued parameters

User-defined table types live in `Database/FreshCart.Database/UserDefinedTypes` (today `OrderItemInput`). Pass a set of rows as one table-valued parameter instead of calling a procedure once per row: build a `DataTable` with one column per type column in order and pass `AsTableValuedParameter(<type name constant>)`. The type name is a constant, never a literal in a repository. No repository uses a table-valued parameter yet.

## Paging, counts and parents with children

- Paged reads take search, sort, direction, offset and page size and return one page from one procedure, `PageResult<Entity>`; the total count is the `TotalCount` column (`COUNT(*) OVER ()`) of the rows, read from the first row. See [SQL coding standards](SQL_CODING_STANDARDS.md#paged-read-template) and [How to add a paged list](API_CODING_STANDARDS.md#how-to-add-a-paged-list).
- Load a parent with one procedure and its children with their own procedure keyed by the parent id; assemble the aggregate in the service, never with a multi-result-set procedure.

## Registration

`AddFreshCartRepositories` in `FreshCart.Repository/DependencyInjection.cs` registers each repository interface with its implementation as `AddTransient`, plus `IDbConnectionFactory`, `IIdGenerator`, the keyed transient `IUnitOfWork` (`UnitOfWorkKeys.Operation`) and the Dapper type handler for `DateOnly`. Add new repositories there.
