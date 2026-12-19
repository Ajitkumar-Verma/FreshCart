# SQL coding standards

Read with the [mandatory rules](AI_RULES.md). Applies to `FreshCart-API/Database/FreshCart.Database`. The schema follows the DineOps SQL conventions (GUID keys, `InternalId`, audit columns, soft delete); the places where the existing objects differ are listed in the [migration plan](MIGRATION_PLAN.md).

## Database project layout

| Folder / file | Contents |
| --- | --- |
| `Tables/<Table>.sql` | One `CREATE TABLE` per file, with its indexes and constraints |
| `Stored Procedures/<Procedure>.sql` | One procedure per file, named `<Entity>_<Action>` |
| `Views/<View>.sql` | Read-only views shared by several procedures (`OrderDocumentCurrent`, `ProductAlertState`) |
| `UserDefinedTypes/<Type>.sql` | One table type per file (`OrderItemInput`) |
| `Security/*.sql` | Database roles and grants (`FreshCartApp`, `FreshCartReadOnly`, `ApplicationRolePermissions.sql`) |
| `Seed/<Name>.sql` | Seed data, one concern per file, idempotent: `Roles.sql` and `Categories.sql` (reference data, run on every publish) and `DemoData.sql` (dummy demo data, never run by a publish; see below) |
| `PostDeployment.sql` | The single post-deployment script. It only includes focused scripts with `:r` (`Seed\Roles.sql`, `Seed\Categories.sql`, `Security\ApplicationRolePermissions.sql`); it holds no logic of its own |

Every new table, procedure, view or type file is added to `FreshCart.Database.sqlproj` exactly once (`Build`); seed scripts are `None` items included by `:r`. The project builds to a schema; building never publishes it.

## Fresh database

A fresh database is built from the project alone: publish `FreshCart.Database` to an empty database and `PostDeployment.sql` runs the reference seeds. No migration chain is needed for a new database. Details and demo data are in [Build and test](BUILD_AND_TEST.md#create-a-fresh-database).

Changes for an existing database are deployment-script changes: generate and review the publish script, take a backup, rehearse on a restored copy, then apply. Never rewrite a script that has been applied anywhere, and never hide a destructive change in a source build.

## Style

- Keywords and data types in uppercase: `UNIQUEIDENTIFIER`, `BIGINT`, `BIT`, `NVARCHAR`, `DATETIME2`, `CREATE PROCEDURE`, `SELECT`. The oldest files mix lower-case types; normalise a file when you next edit it.
- Schema `dbo`; table names plural PascalCase (`Categories`, `OrderItems`, `ShopMemberships`); procedure names `<Entity>_<Action>` (`Category_GetAll`, `Order_SetStatus`).
- One column or constraint per line, aligned where practical; each parameter on its own line; `SET NOCOUNT ON;` at the start of every procedure.
- Named constraints: `PK_<Table>`, `FK_<Table>_<Referenced>_<Column>`, `UQ_<Table>_<Columns>`, `IX_<Table>_<Columns>`, `CK_<Table>_<Rule>`, `DF_<Table>_<Column>`. Foreign keys are table-level constraints in the table's own file.
- Declare comparison flags once at the start of a procedure (`DECLARE @IsDeleted BIT = 0;`) and use the variable; no inline `0` or `1` literals for flags, no status text literals (pass them in from the C# constants).
- Predicates, columns and parameters on separate lines for readability.

## Table conventions

| Element | Rule |
| --- | --- |
| Key | `Id UNIQUEIDENTIFIER NOT NULL` with `DEFAULT (NEWSEQUENTIALID())` as the **nonclustered** primary key `PK_<Table>` |
| Internal order | `InternalId BIGINT IDENTITY(1,1) NOT NULL` with `UQ_<Table>_InternalId UNIQUE CLUSTERED` |
| Foreign keys | Reference the target's `Id`, named table-level constraints, including `CreatedBy`, `UpdatedBy`, `DeletedBy` to `Users(Id)` |
| Audit | `CreatedBy`, `CreatedOn DATETIME2(7)` (default `SYSUTCDATETIME()`), `CreatedDate DATE`, `UpdatedBy`, `UpdatedOn` |
| Soft delete | `IsDeleted BIT NOT NULL DEFAULT 0`, `DeletedBy`, `DeletedAt`; rows are never hard-deleted |
| Money | `DECIMAL` with explicit precision and scale; the currency is stored beside the amount |
| History | Orders, items, payments, refunds, revisions, documents, the loyalty ledger and audit logs store the facts as of the time; later catalog changes do not rewrite them |
| Indexes | In the table's own file after the `CREATE TABLE`; filtered unique indexes for reusable business keys (an active slug, SKU or coupon code) |

Fixed enum-like lookup tables may use an `INT` key. Editable dropdown values belong in a lookup table, not in code (see [Dropdowns, lists and pages](DROPDOWNS_LISTS_PAGES_DESIGN.md)).

## Stored procedures

- One responsibility: one focused read, or one write to one table. The service combines procedures inside its unit of work.
- No `BEGIN TRAN`, `COMMIT` or `ROLLBACK` in a procedure; the service owns the transaction.
- No business validation messages, workflows or follow-up result sets from writes; constraints keep integrity.
- A write reports success with an `@Succeeded BIT OUTPUT` parameter set from `@@ROWCOUNT`, which `StoredProcedureExecution` reads. The service reads the changed row through a separate read procedure.
- Every read and update filters live rows (`IsDeleted = @IsDeleted`).
- Soft delete is an `UPDATE` setting `IsDeleted`, `DeletedBy`, `DeletedAt`; the service checks child references first.
- Paged reads are one procedure `<Entity>_GetPage` taking `@Query`, the feature's filters, `@Skip`, `@Take`, `@SortBy` and `@SortDescending`; they return the page rows with `TotalCount = COUNT(*) OVER ()` on each row, sort with `CASE` on the allowed keys plus a deterministic tie-break (`InternalId`), and never use dynamic SQL. See [Paged read template](#paged-read-template).
- Shop-scoped reads and writes take the shop id and check it in the `WHERE`; access checks themselves are procedures (`Shop_CanManage`, `Shop_CanManageMemberships`) called by the service.
- Procedures never grant or change permissions; permissions live in `Security`.

```sql
CREATE PROCEDURE dbo.Category_SoftDelete
(
    @CategoryId UNIQUEIDENTIFIER,
    @DeletedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Categories
    SET    IsDeleted = 1,
           DeletedBy = @DeletedBy,
           DeletedAt = SYSUTCDATETIME(),
           UpdatedBy = @DeletedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @CategoryId
           AND IsDeleted = @IsDeleted;
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
```

## Paged read template

`dbo.Auth_UserGetPage` is the reference (`Stored Procedures/Auth_UserGetPage.sql`). Copy the shape:

```sql
CREATE PROCEDURE dbo.<Entity>_GetPage
(
    @Query NVARCHAR (160),
    @RoleName NVARCHAR (256) = NULL,   -- the feature's own filters, NULL means no filter
    @Skip INT,
    @Take INT,
    @SortBy NVARCHAR (40),             -- an allowed key; the service has already validated it
    @SortDescending BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT row.Id, row.InternalId, row.Name, row.CreatedOn
        FROM   dbo.<Table> AS row
        WHERE  row.IsDeleted = @IsDeleted
               AND (@Query = N'' OR CHARINDEX(@Query, row.Name) > 0)
               AND (@RoleName IS NULL OR ...))
    SELECT   Id, Name, CreatedOn,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending  THEN CASE @SortBy WHEN N'name' THEN Name END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name END END DESC,
             CASE WHEN @SortDescending = @Ascending  THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
```

- One `CASE` pair (ascending, descending) per **data type**: never mix text, numbers and dates inside one `CASE`, SQL Server would convert them to one type. Add a pair per type that the list sorts on.
- The tie-break is last and always the same direction as the default order, so pages never overlap or skip rows.
- Search uses `CHARINDEX` on bounded columns (name, email, number), never a leading-wildcard `LIKE` on large text; the query is trimmed by the service and an empty query means no search.
- A to-many value shown in the list (roles) is a `STRING_AGG ... WITHIN GROUP (ORDER BY ...)` subquery in the CTE, so the page needs no second query.
- Keep `IsDeleted` and the same scope checks (owner, shop, membership) as the unpaged procedure. `TotalCount` is 0 when the page is past the last row (no row to carry it); the client then returns to page 1.

## The current schema

| Area | Tables |
| --- | --- |
| Identity | `Users`, `Roles`, `UserRoles`, `UserClaims`, `RoleClaims`, `UserLogins`, `UserTokens`, `RefreshTokens` |
| Catalog | `Categories`, `Products`, `ProductVariants`, `ProductImages`, `ProductPriceHistory`, `ProductTaxSettings` |
| Marketplace | `Shops`, `ShopBranches`, `ShopMemberships`, `DeliveryZones`, `DeliverySlots`, `BranchTaxSettings`, `Inventory`, `StockMovements` |
| Shopping | `Addresses`, `Carts`, `CartItems`, `Wishlists`, `WishlistItems`, `Coupons`, `CouponUsage`, `ShoppingPreferences`, `ProductAlerts`, `ShopLoyaltyPrograms`, `LoyaltyLedger`, `LoyaltyOrderChecks` |
| Orders | `Orders`, `ShopOrders`, `OrderItems`, `OrderStatusHistory`, `OrderRevisions`, `OrderDocuments`, `OrderBalanceReceipts`, `OrderEmails`, `OrderDisputes`, `SubstitutionProposals`, `ShipmentTracking`, `CheckoutAttempts` |
| Payments and refunds | `Payments`, `PaymentWebhookEvents`, `Refunds` |
| Returns | `ReturnPolicies`, `ReturnRequests`, `ReturnHistory` |
| Reviews and support | `Reviews`, `ReviewReports`, `SupportCases`, `SupportMessages`, `SupportAttachments` |
| Platform | `Notifications`, `AuditLogs` |

Views: `OrderDocumentCurrent`, `ProductAlertState`. User-defined type: `OrderItemInput`. Roles seeded: `Customer`, `ShopOwner`, `ShopStaff`, `PlatformAdmin`. `System_SchemaReadiness` and `System_IndexReadiness` report whether a database has the objects the API needs.

## Seed scripts

- `Seed/Roles.sql` and `Seed/Categories.sql` are reference data run by `PostDeployment.sql` on every publish, together with `Security/ApplicationRolePermissions.sql`. They only add what is missing and never change existing rows.
- `Seed/DemoData.sql` is the dummy demo data for local testing (shops, branches, products, stock, delivery coverage, coupons, loyalty programs, addresses, wishlists and sample orders). It is a `None` item in the project, **not** included by `PostDeployment.sql`, and is loaded on request by `tools/Initialize-FreshCartDemo.ps1` (or `sqlcmd -i`), never by a production publish. Demo accounts are created through the API (registration; the administrator role is granted by the script) because passwords must be hashed by the application.
- Seed scripts are idempotent (`MERGE` or `IF NOT EXISTS`), one concern per file, with fixed ids so references stay stable. A new seed is a `None` item in `FreshCart.Database.sqlproj`; add it to `PostDeployment.sql` only when it is reference data every database needs.

## Verification

- Build the project (`FreshCart-API/Database/FreshCart.Database/FreshCart.Database.sqlproj`) with the MSBuild of a Visual Studio installation that has SSDT (`dotnet build` cannot build it); the build is a schema check only.
- Apply one new or changed procedure to a disposable copy without publishing: restore a backup of a LocalDB database under a new name (`RESTORE DATABASE <scratch> FROM DISK = ... WITH MOVE ...`), run the procedure file with `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -I -d <scratch> -i <file>` (`-I` keeps `QUOTED_IDENTIFIER` on) and point the API's `ConnectionStrings__FreshCart` at the scratch database; drop it afterwards.
- Publish to a disposable database (LocalDB) and check `System_SchemaReadiness`, the seed counts, and the changed workflow through the API.
- Do not publish to a shared or production database from a development session.
