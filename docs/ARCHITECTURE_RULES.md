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
13. **Repositories call stored procedures only.** Do not add inline SQL. Define procedure names in the single `StoredProcedure.cs` catalog with one class and commented domain sections, define procedures in the SSDT database project, and pass input values as parameters.
14. **Format Dapper calls consistently.** Use the injected scoped `IUnitOfWork` directly: await `GetConnectionAsync(cancellationToken)` and supply `Transaction` to Dapper. Do not wrap repository operations in connection callbacks. Construct `CommandDefinition` on multiple lines with named `commandText`, a readable multiline `parameters` object, `transaction`, `commandType`, and `cancellationToken` arguments; use the shared stored-procedure constants for `commandText`.
15. **Keep stored procedures small and single-purpose.** Each procedure should perform one straightforward read or one write operation. Writes target one table; a simple read may join related tables when needed to return a useful result. Do not call one stored procedure from another, combine multiple writes into one procedure, put multi-step business workflows or complex fetch-then-mutate logic in SQL, or manage transactions with `BEGIN TRANSACTION`, `COMMIT`, or `ROLLBACK` inside application procedures.
16. **Coordinate multi-step writes in services.** Fetch the data needed for decisions through repository methods, apply business rules in the service, then call the focused repository methods in order. Use the scoped `IUnitOfWork` transaction around the full workflow; if a later operation fails, roll back earlier writes so partial records are not persisted.
17. **Use the scoped unit of work for multi-repository writes.** Start one transaction, ensure all repositories use that scoped unit of work and pass its transaction to Dapper, then commit with `Save` or roll back with `Rollback`. Join an existing transaction without committing, rolling back or disposing the caller-owned transaction.
18. **Use shared exception types.** Throw application exceptions from `FreshCart.Common.Exceptions`; do not return raw database/system exception messages to clients.
19. **Keep one exception type per declaration, but group these related application exception declarations in `ApplicationExceptions.cs`.** Add a new app exception in that file and add its error code to both English and French catalogs.
20. **Use shared guards and identifiers.** Prefer `FreshCart.Common.Validation.Guard` for common input checks. Generate GUIDs once in services with `IUnitOfWork.GeneratePrimaryKey()` before insert, keeping foreign keys distinct; do not change an existing integer-key schema without a coordinated migration.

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
CONSTRAINT FK_Addresses_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
```

Do not put inline `REFERENCES` clauses on column definitions. Keep the column and its named foreign-key constraint in the same table file. Apply this style to all relationships, including audit-user fields.

## C# model and DTO conventions

- Use `class` declarations with public `{ get; set; }` properties for requests, responses, DTOs, shared models, and internal data holders. Do not use positional records, `record class`, `record struct`, or `init` accessors for these types.
- Put validation attributes on request properties. Preserve property names, nullability, JSON field names, and existing validation limits when refactoring a contract.
- Initialize non-nullable strings and collections. Use the single ProfileMapper configuration to map request, entity, DTO and response contracts; object initializers remain appropriate for constructing service-owned commands and business results.
- Keep shared DTOs in `FreshCart.Common`, exactly one type per matching file. Service/repository interface files contain their interface, with XML-documented operations separated by blank lines. Implementation-only helpers also use separate files; do not nest model classes.
- Constructor injection in controllers, services, and repositories remains appropriate; those classes are implementation types rather than DTO declarations.
- Exception metadata and infrastructure contracts such as `IUnitOfWork.Transaction` may remain read-only. They represent failure information and connection ownership, not editable DTOs.

## File responses

The standard JSON envelope applies to API JSON responses and errors. A documented successful file-download endpoint returns its declared file content type and attachment; its errors still use the localized envelope. The invoice PDF endpoint follows this explicit file-response contract.

## Checking these conventions

Build the API, then run these commands from `src`:

```powershell
./tests/Test-CodingStandards.ps1
./tests/Test-Passwords.ps1
./tests/Test-OrderDocuments.ps1
```

The standards check scans active C# source for record/init declarations, mutable DTO properties, interface documentation, layer imports, and repository parameter formatting. It checks SQL object filenames and project includes, resource-key parity, request-property validation, and JSON compatibility. It covers these selected rules; code review is still required for business rules, authorization, transaction scope, and SQL workflow design. The API regressions exercise password recovery/session revocation and combined checkout/documents/email delivery using temporary databases.

## Frontend architecture and interaction rules

All frontend work must also follow [FreshCart frontend architecture and design rules](FRONTEND_ARCHITECTURE_RULES.md): explicit human-readable detail fields, fixed and full-width grids, Create actions in the toolbar, shared medium controls, filter popups with Apply/Reset and retained state, separate wishlist/product-management routes, compact eight-product pages, shared produce-store color tokens and accessible menus/dialogs. Technical identifiers remain internal; authorized APIs return related display names.


## Mandatory repository-wide standard update — 11 December 2026

Follow [the consolidated coding standards](../src/docs/CODING_STANDARDS.md) for existing code and all future changes. These rules supersede earlier exceptions: one class per file (including exceptions, helpers and procedure constants); block-bodied methods; one blank line between properties/methods; complete XML summaries, parameters and returns; localized property validation; explicit request/entity/DTO/response mapping; one-table writes with separate read procedures; fresh service-generated row IDs; database-backed editable dropdowns; readable multiline C#/SQL/JSX and Windows CRLF. Retain service-side authorization, existence and concurrency checks.

Identity tables now use unprefixed names. The [manual per-table migration guide](../src/docs/migrations/identity-table-names/README.md) must be followed before publishing the renamed schema to an existing database. Source refactoring is not a live database migration. The consolidated document records remaining behavioral migrations separately from completed formatting changes.

### SQL read/write and predicate clarification

A create/update procedure must not select the saved row afterward. Perform the write, then call the dedicated Get procedure from the coordinating service inside the same transaction and guard required results. Branch/product tax writes now follow this pattern. Use declared filter variables such as DECLARE @IsDeleted BIT = 0 rather than literal IsDeleted = 0 predicates in stored procedures. Keep SQL keywords uppercase and lists multiline. Preserve existing affected-row behavior when introducing declarations; do not silently enable NOCOUNT where callers depend on row counts.

### Central catalogs — latest user convention

Keep stored procedure constants in one StoredProcedure.cs class with commented domain sections. Keep all configured AutoMapper mappings in one ProfileMapper class with commented domain sections. Do not duplicate names or rules in separate domain catalogs/profiles. MappingRegistration is infrastructure only. Services use injected IMapper; assign authorized roles/localized values explicitly after mapping to the DTO. Never reverse-map sensitive account, ownership or financial fields from a request.

## Contract mapping conventions — 11 December 2026

Use one central AutoMapper Profile named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, grouped by domain comments. Define CreateMap<TSource, TDestination>(MemberList.Destination) with ForMember/MapFrom for mapped fields and ForMember/Ignore for service-owned or excluded fields. MappingRegistration configures the singleton IConfigurationProvider and scoped IMapper; the API validates and compiles the configuration at startup. Do not create separate domain profiles, use static global mappers, duplicate rules in services, map onto tracked entities, or reverse-map account, ownership or financial fields from requests. Services retain permissions, identity generation, transactions, pricing and localized descriptions; controllers project application DTOs to public responses.

Class/file names do not end in Dto or Entity. Namespaces distinguish layers: using DTOs = FreshCart.Common.Dto; using Entities = FreshCart.Common.Entities; using GetDTOs = FreshCart.Common.Requests.Get; using PostDTOs = FreshCart.Common.Requests.Post; using PutDTOs = FreshCart.Common.Requests.Put; using DeleteDTOs = FreshCart.Common.Requests.Delete; using ResponseDTOs = FreshCart.Common.Responses;. Import only aliases used by that file. Use short qualified names such as DTOs.Tax.OrderTaxLine; do not write global:: or full namespace paths in method signatures. Keep one class per file and no leading blank lines.

All DataAnnotations length/range bounds and literal format patterns, including zero bounds, reference named ValidationLimits/ValidationPatterns or an existing policy constant. Common defaults reference ContractDefaults, ConfigurationDefaults or their domain policy. Use public localized ValidationMessages resources and ValidationKeys; decimal Range limits use invariant parsing. Property validation supplements service checks for persisted state and authorization.

Route-only writes with identifiers have operation-specific request classes under the matching HTTP verb/domain and input DTOs. Bind these with [FromRoute], map explicitly, and keep route names, authentication and ownership checks intact. Operations without request data do not require empty request classes. Multipart upload models stay in the API where IFormFile belongs; file responses remain binary.

Leave exactly one blank line between consecutive repository calls. Expand controller conversion chains into separate service-result, DTO and public-response statements. Constant declarations remain consecutive within their commented sections; the blank-line property rule does not apply to constants.

AutoMapper is pinned to 16.3.0 for .NET 8. Its license can be supplied outside source control through AUTOMAPPER_LICENSE_KEY; see https://docs.automapper.io/en/stable/License-configuration.html. Do not embed a key or suppress missing-license diagnostics. No license was purchased or activated by this refactor.

## Direct Unit of Work and key generation — 12 December 2026

BaseService.InitialiseUnitOfWork reads only ConnectionStrings:FreshCart. Await initialization in every controller-facing business service operation; no organisation parameter or connection-name interpolation is supported. The same scoped IUnitOfWork is injected into services and repositories. Services call BeginAsync, Save and Rollback directly; repositories obtain GetConnectionAsync and supply Transaction on every command. Do not introduce WithConnectionAsync or ExecuteTransactionAsync callbacks.

The dependency-injection request/job scope owns disposal. Do not use await using on the shared unit of work inside individual service methods: nested calls must retain the same connection and transaction. A standalone caller that creates its own unit of work may dispose it with await using. Transactions started by a workflow are committed/rolled back there; joined transactions remain owned by their caller. Preserve the workflow's isolation level and propagate cancellation/errors.

GeneratePrimaryKey delegates to Guid.NewGuid(). Generate IDs in services and pass them through repository commands; do not implement custom timestamp/sequence/byte-layout GUID algorithms. Foreign keys and new row IDs remain independent. The API uses no organisation-specific database lookup.

Write procedures perform one write to one table and return no result set. A required concurrency outcome uses @Succeeded BIT OUTPUT, initialized to zero before early-return guards. Keep atomic locking/predicate reads inside write commands; separate read procedures provide returned entities. The service reads back and applies Guard.Found before committing its owned transaction. Deploy the matching API and changed procedures together after reviewing the database deployment plan.
