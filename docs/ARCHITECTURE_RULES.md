# FreshCart Architecture Rules

Apply these rules whenever you add or change a feature. The goal is to keep contracts visible and implementation details in the correct layer.

## Method and interface rules

1. **Add a public operation to its interface and implementation together.** Every new service operation belongs in `FreshCart.IService` and its implementation in `FreshCart.Service`. Every new persistence operation belongs in `FreshCart.IRepository` and its implementation in `FreshCart.Repository`.
2. **Keep signatures aligned.** Method name, parameters, return type, nullability, and cancellation-token behavior must match between the interface and implementation.
3. **Document each new interface method with a one-line XML summary.** The summary states what the method guarantees, including relevant conditions or outcomes. Keep implementation-only details in the concrete class.
4. **Separate interface methods visually.** Leave one blank line between each method declaration, including its XML summary, so each contract operation is easy to scan.
5. **Use shared constants for reusable values.** Put application roles, error codes, route segments, header names, claim names, and policy/configuration values in appropriately named classes under `FreshCart.Common.Constants`; reference those constants instead of repeating string or numeric literals across controllers, services, repositories, and middleware. Keep localized user-facing text in the English/French catalogs.
6. **Put business conditions in service logic, not controllers or repositories.** If a condition changes the public behavior of an operation, describe that behavior in the interface method summary and implement it in the service.
7. **Controllers call service interfaces only.** They handle HTTP binding/status codes and delegate feature behavior; they do not contain database access or business rules.
8. **Document controller actions for Swagger.** Add XML summaries and parameter/response descriptions, bind inputs explicitly with `[FromBody]`, `[FromQuery]`, `[FromRoute]`, or `[FromHeader]`, and declare every expected response with `ProducesResponseType` and its response type where a body is returned. Keep the API reference guide in `docs/API_DOCUMENTATION.md` current when routes or status codes change.
9. **Return a consistent API envelope.** Every success and error response includes the HTTP status in `ApiResponse<T>`. Include localized messages and trace information; successful results go in `data`, while errors set `success` to `false`, set an error `code`, and use `data: null`.
10. **Handle controller failures consistently.** Use action-level try/catch to return localized `ApiResponse<T>` bodies for `AppException` and unexpected failures; rethrow request cancellation. Log unexpected errors and never expose raw exception messages.
11. **Use the framework's controller activation.** Register MVC with `AddControllers()` and do not add redundant controller registrations. MVC creates a controller for each request and resolves its dependencies from that request's service scope. Services, repositories, and the unit of work are scoped; stateless connection factories, ID generators, and configuration objects may be singleton. Do not inject scoped services into singleton services.
12. **Services call repository interfaces only.** They validate inputs, apply business rules, coordinate multiple repositories, and map results to shared contracts.
13. **Repositories call stored procedures only.** Do not add inline SQL. Define procedure names in `src/DataLayer/FreshCart.Repository/StoredProcedure.cs`, define procedures in the SSDT database project, and pass input values as parameters.
14. **Format Dapper calls consistently.** Use `IUnitOfWork.WithConnectionAsync` to supply the scoped connection and current transaction to repository operations; do not repeat connection-opening logic in repositories. Construct `CommandDefinition` on multiple lines with named `commandText`, a readable multiline `parameters` object, `transaction`, `commandType`, and `cancellationToken` arguments; use the shared stored-procedure constants for `commandText`.
15. **Keep stored procedures small and single-purpose.** Each procedure should perform one straightforward read or one write operation. Writes target one table; a simple read may join related tables when needed to return a useful result. Do not call one stored procedure from another, combine multiple writes into one procedure, put multi-step business workflows or complex fetch-then-mutate logic in SQL, or manage transactions with `BEGIN TRANSACTION`, `COMMIT`, or `ROLLBACK` inside application procedures.
16. **Coordinate multi-step writes in services.** Fetch the data needed for decisions through repository methods, apply business rules in the service, then call the focused repository methods in order. Use the scoped `IUnitOfWork` transaction around the full workflow; if a later operation fails, roll back earlier writes so partial records are not persisted.
17. **Use the scoped unit of work for multi-repository writes.** Start one transaction, ensure all repositories use that scoped unit of work and pass its transaction to Dapper, then commit with `SaveChangesAsync`/`CommitAsync` or roll back on failure.
18. **Use shared exception types.** Throw application exceptions from `FreshCart.Common.Exceptions`; do not return raw database/system exception messages to clients.
19. **Keep one exception type per declaration, but group these related application exception declarations in `ApplicationExceptions.cs`.** Add a new app exception in that file and add its error code to both English and French catalogs.
20. **Use shared guards and identifiers.** Prefer `FreshCart.Common.Validation.Guard` for common input checks. Generate GUIDs once before insert when the entity/schema uses GUID keys; do not change an existing integer-key schema without a coordinated migration.

## Example: adding a service operation

For a new `GetOrderAsync` operation:

- Add an XML-documented `GetOrderAsync(...)` signature to `IOrderService`.
- Implement that exact signature in `OrderService`; add validation and business-condition handling there.
- If persistence is needed, add the corresponding XML-documented method to `IOrderRepository` and implement it with Dapper calling a named stored procedure.
- Add the procedure name to `StoredProcedure.cs` and the SQL definition to the database project.
- Keep the controller action thin: bind the HTTP input, call `IOrderService`, and translate the result to an HTTP response.

## SQL file organization rules

- **One table per SQL file.** Name every file after its table (for example, `Tables/Products.sql` contains only `dbo.Products`). Do not combine unrelated table definitions in a file such as `Marketplace.sql`.
- **One stored procedure per SQL file.** Name each file after the procedure (for example, `Stored Procedures/Product_GetById.sql`). Keep the procedure definition and its required body together in that file only.
- **Keep each standalone deployment script focused on one purpose.** Name scripts clearly and split unrelated seed, migration, or maintenance operations into separate files. The SSDT post-deployment entry point may include the focused seed scripts in order.
- **Keep indexes and other database objects in clearly named object files** when they are managed as independent SSDT objects; use a descriptive object name for each file.
- **Update the SQL project manifest whenever files are added, renamed, or removed.** Ensure every object file is included exactly once and obsolete combined files are removed.

## Table schema and formatting rules

- **Format table DDL for scanning.** Use `CREATE TABLE dbo.TableName`, then one indented column or constraint per line, with aligned names/types where practical. Avoid single-line table definitions.
- **Use `Id UNIQUEIDENTIFIER` as the primary key.** Use `NEWSEQUENTIALID()` as its database default. Add `InternalId BIGINT IDENTITY(1,1)` as a unique clustered alternate key; SQL Server allows only one primary-key constraint, so `InternalId` is not a second primary key.
- **Use GUID foreign keys that reference the target table’s `Id`.** Declare the foreign key in the same table creation file as the column/table, not in a separate combined relationship file. Keep FK names and columns clear.
- **Add audit fields to persisted tables:** `CreatedBy`, `CreatedOn`, `CreatedDate`, `UpdatedBy`, and `UpdatedOn`. Keep soft-delete fields (`IsDeleted`, `DeletedBy`, `DeletedAt`) and use updates to mark deletion; do not hard-delete application records.
- **Keep indexes with their table.** Put indexes after the `CREATE TABLE` statement in that table’s named file, with `GO` separators as needed. Do not create a separate index file for an index that belongs to one table.
- **Use one SQL file per table and one SQL file per stored procedure.** Table files match the table name; procedure files match the procedure name. Format stored procedures with readable line breaks and indentation.
- **Keep scripts focused.** One seed, migration, or deployment action per script file. The SSDT post-deployment script can include those focused files in dependency order.
- **Update the SQL project manifest** when adding/removing objects and check that each object file is included exactly once.


## Foreign-key declaration style

In every table file, declare foreign keys as named table-level constraints inside the `CREATE TABLE` statement:

```sql
UserId UNIQUEIDENTIFIER NOT NULL,
CONSTRAINT FK_Addresses_AspNetUsers FOREIGN KEY (UserId) REFERENCES dbo.AspNetUsers(Id)
```

Do not put inline `REFERENCES` clauses on column definitions. Keep the column and its named foreign-key constraint in the same table file. Apply this style to all relationships, including audit-user fields.

## Tenant isolation rules

- Resolve every request to one active tenant from its configured hostname/domain. Development may use `X-Tenant-Id` as a local override only.
- Tenant JWTs include `tenant_id`. Authentication and refresh reject a mismatch between the resolved tenant and the token claim. Never trust a tenant ID from a body or query string.
- Every tenant-owned table has `TenantId`, a named foreign key to `dbo.Tenants(Id)`, and tenant access indexes declared in that table's SQL file.
- Every stored procedure that accesses tenant-owned data accepts required `@TenantId UNIQUEIDENTIFIER`, constrains reads, joins, and writes to it, and persists it on insert. Tenant-scoped procedures fail closed if `@TenantId` is null. Do not use optional predicates that disable tenant filtering.
- Every repository call passes the scoped `ITenantContext.TenantId`. Service authorization alone is not sufficient tenant isolation.
- Public catalog and delivery reads remain scoped to the tenant resolved from the hostname.
- Cross-tenant PlatformAdmin access is allowed only through explicitly documented platform-wide operations. It must not weaken tenant-scoped procedures.
- Hostnames are normalized and unique. Tenant lookup procedures are the only initial lookup exception because tenant context does not exist before host resolution.
- Keep backfills in post-deployment scripts, but declare schema columns, foreign keys, and indexes in individual table scripts so SSDT sees them before procedure compilation.
- Isolation is complete only after auditing every procedure and Dapper call, checking insert tenant persistence, and verifying cross-tenant reads and writes are denied.
