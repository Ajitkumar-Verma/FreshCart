# FreshCart coding standards

These rules apply repository-wide, including existing code during refactoring. User requirements on 11 December 2026 override earlier exceptions. Do not begin another roadmap feature while its touched code violates these rules.

## Files and formatting

- One class per file, named after that class. This includes exceptions, private helper models and procedure-constant groups. Do not group related classes in one file. Use namespace/folder organization instead of nested class containers.
- Models are classes with public get/set properties. Separate properties and methods by exactly one blank line. Avoid positional records and init-only binding models.
- Methods use an explicit block body. Do not use expression-bodied methods. Lambdas remain appropriate for callbacks and LINQ; they are not named methods.
- Leave exactly one blank line between consecutive repository calls, including awaited reads, writes and not-found guards. Keep each call on its own statement; do not change call order, authorization or transaction boundaries.
- Put each statement on its own line. Expand object initializers, branches, loops, catches and return paths for readability. Separate preparation/loops/guards from the final return with a blank line.
- Format C# consistently using the compiler syntax tree/formatter. Format JS, JSX and CSS with Prettier. Preserve Windows CRLF endings. Do not compress components or complete pages into one line.

## Contracts and documentation

- Every service/repository operation is declared on its interface and implemented with the same types, nullability and cancellation behavior.
- Interface and controller methods require XML summary, a param tag for every parameter, typeparam tags where applicable, and returns for non-void operations. Describe what a nullable/not-found result means. Controller actions additionally declare binding sources, status codes and response types.
- Avoid empty or misleading XML descriptions. Task-returning writes describe completion, not a nonexistent entity result.
- Controllers bind requests and delegate to services. They use the common success/error envelope and consistent cancellation/error handling.

## Requests, entities, DTOs and responses

- Define a dedicated request class for each mutating operation with only the fields that operation accepts. Organize under Common/Requests/Post, Put, Patch or Delete, then domain. A route-only DELETE should bind a route request; do not invent an HTTP body solely to fit a folder convention.
- Required/length/range/format/compare validation belongs on request properties. Use public localized ValidationMessages resources and ValidationKeys constants. English and French resource keys must match. Add other languages deliberately with complete translations.
- Validation attributes do not replace database-dependent invariants. Services must still check existence, authorization, stock, capacity, payment/reward balance, status transitions and concurrent changes.
- Fetch a persisted entity by its identifier before modifying it. Guard.Found returns it or throws the standard NotFoundAppException. Preserve authorization ordering to avoid exposing another user's resources.
- Keep persistence entities under Entities, intermediate contracts under Dto and public response allowlists under Responses by verb/domain. Dedicated mappers transform request → command/entity and entity → DTO → response. Never expose a database row just because its current fields happen to match the UI.
- Map fields explicitly; avoid mass assignment of ownership, audit, balance or role fields. Async/resource validation remains in services, not mapper code.

## Keys, database work and transactions

- Use IUnitOfWork.GeneratePrimaryKey() in services to generate a new row ID once, before calling the repository. Pass it through to the stored procedure. Foreign keys such as ShopId and OrderId remain separate values; do not reuse them as the identity of preference/tracking rows.
- A write procedure performs one INSERT, UPDATE or soft DELETE on one table, with no follow-up SELECT and no transaction control. Use another read procedure when the caller needs refreshed data. Do not add unnecessary reads when the write contract only returns completion.
- Service workflows coordinate multiple repository calls in one unit-of-work transaction when atomicity is required. Preserve concurrency predicates, lock ordering, idempotency and affected-row checks when splitting legacy procedures.
- Read procedures may join/aggregate related tables for a defined response, including reports. Do not split a coherent reporting query into many calls merely to reduce its line count.
- One table definition or one stored procedure per SQL file. Every insert/update seed or migration file targets one table. A deployment orchestrator may include those files but must not contain combined multi-table writes.
- Declare soft-delete filter values once per procedure (for example DECLARE @IsDeleted BIT = 0), then use the variable in predicates. SQL keywords are uppercase: SELECT, JOIN, AND, EXISTS, WHERE, INSERT INTO and UPDATE. Do not hardcode IsDeleted = 0 in predicates.
- Procedure parameters use a parenthesized, multiline list. INSERT targets and VALUES use separate multiline lists with one item per line. SELECT columns and conditions must be readable. Use named table-level foreign keys, explicit columns and parameterized calls.
- Repositories use the single StoredProcedure.cs catalog, containing one class with commented domain sections. Each SQL procedure name is declared once. No inline SQL or string-built procedure names.
- Business/audit tables use GUID Id, an internal identity key, audit fields and soft deletion according to the established schema. Immutable ledgers are adjusted by new rows, not by editing history.

## Values and dropdowns

- Put stable protocol codes, technical limits, identifiers and policy constants in named const/static classes or enums. Do not turn arbitrary repeated literals into meaningless numbered constants.
- Editable business dropdowns belong in domain lookup tables with stable keys, display labels, ordering and activation. Expose authorized read/management APIs and consume them from shared UI hooks. Seed each lookup table in its own script.
- Workflow codes are stable backend enums/constants whose transitions are validated by services. API-provided localized options should carry stable codes; the browser must not invent new workflow states.
- Monetary rates and rewards policies are explicit policy decisions. Moving a policy to a table requires effective-date/version rules so historical orders remain reproducible. Never silently change historical invoices when editing a lookup.

## Identity names and release

Identity tables are Users, Roles, UserRoles, UserClaims, RoleClaims, UserLogins and UserTokens. Framework class names may still contain Identity terminology; database table names must not retain the AspNet prefix.

The seven scripts in migrations/identity-table-names each rename one existing table. They are manual maintenance-deployment scripts, not SSDT post-deployment scripts. Stop application traffic, back up the database, run each rename script, review and publish the SSDT deployment plan, then deploy the API. Renaming files/source alone does not migrate a running database. Never accept a deployment plan that drops/recreates account tables or loses user data. A collision between old and new names must be resolved before publication. Rollback uses the approved deployment plan or the verified backup.

## Implementation status

Applied across active application source: one-class-per-file extraction (including nested helpers and procedure constants), block-bodied methods, property/method spacing, XML parameter/return additions, frontend formatting, SQL parameter/write layout, identity source/schema renaming, service key generation through the unit of work, public localized attribute resources and request-culture selection.

Branch/product tax create/update procedures now perform only their write; the service reads through the existing Get procedure and Guard.Found inside the same transaction. Soft-delete zero predicates across procedures use a declared variable. Order_Create is now write-only and its repository contract returns completion. Loyalty preference/tracking rows receive independent generated IDs. The loyalty ledger read path now has a persistence entity, intermediate DTO, mapper and response class; participation requests are organized by verb.

The stored-procedure write/read separation and focused per-table migration scripts are now complete for the current 289 procedures. Editable hardcoded dropdowns still require domain-specific product decisions and persisted lookup APIs where applicable. See SQL_WRITE_READ_REFACTOR.md for the current verification and release requirements. No existing application database was migrated.

## Earlier structural refactor verification

API compilation passed with zero warnings/errors. Frontend production compilation passed (existing bundle-size warning remains). Visual Studio SSDT compilation passed and produced a DACPAC after validating the renamed schema and local filter declarations. Static checks verified one class per active C# source file, no expression-bodied named methods, no literal IsDeleted = 0 predicates in active procedures, 347 valid/nonduplicated SQL project entries and clean whitespace. No live database publication, account migration, email delivery or automated test execution was performed.


## Configured mapping and procedure catalog — 11 December 2026

Use one central AutoMapper Profile named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, grouped by domain comments. Define CreateMap<TSource, TDestination>(MemberList.Destination) with ForMember/MapFrom for mapped fields and ForMember/Ignore for service-owned or excluded fields. MappingRegistration configures the singleton IConfigurationProvider and scoped IMapper; the API validates and compiles the configuration at startup. Do not create separate domain profiles, use static global mappers, duplicate rules in services, map onto tracked entities, or reverse-map account, ownership or financial fields from requests. Services retain permissions, identity generation, transactions, pricing and localized descriptions; controllers project application DTOs to public responses.

Per the latest user instruction, keep all stored procedure name constants in DataLayer/FreshCart.Repository/StoredProcedure.cs: exactly one class, commented domain sections, no nested classes, no duplicate domain catalogs. This supersedes earlier guidance to use domain-specific *Procedures.cs files. SQL definitions stay one procedure per SQL file.


The latest mapping convention is a single AutoMapper ProfileMapper class containing all mappings, grouped with domain comments. MappingRegistration only configures dependency injection and startup compilation; mapping rules must not be duplicated there or in services. This supersedes earlier domain-profile guidance.

Constant catalogs: keep const declarations consecutive, with no blank lines between constants and no blank line after the section comment. Separate domain sections with one blank line. Property spacing does not apply to constants.

Central mapping verification: API build passed with zero warnings/errors. ProfileMapper configuration compiled successfully; in-memory checks verified loyalty/user DTO-to-response values, service-owned roles/descriptions and rejection of an unregistered reverse account mapping. No test files were added and no API workers, live database operations or emails were started. StoredProcedure.cs contains 283 unique procedure names with compact constants and commented domain sections.

## Contract mapping conventions — 11 December 2026

Use one central AutoMapper Profile named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, grouped by domain comments. Define CreateMap<TSource, TDestination>(MemberList.Destination) with ForMember/MapFrom for mapped fields and ForMember/Ignore for service-owned or excluded fields. MappingRegistration configures the singleton IConfigurationProvider and scoped IMapper; the API validates and compiles the configuration at startup. Do not create separate domain profiles, use static global mappers, duplicate rules in services, map onto tracked entities, or reverse-map account, ownership or financial fields from requests. Services retain permissions, identity generation, transactions, pricing and localized descriptions; controllers project application DTOs to public responses.

Class/file names do not end in Dto or Entity. Namespaces distinguish layers: using DTOs = FreshCart.Common.Dto; using Entities = FreshCart.Common.Entities; using GetDTOs = FreshCart.Common.Requests.Get; using PostDTOs = FreshCart.Common.Requests.Post; using PutDTOs = FreshCart.Common.Requests.Put; using DeleteDTOs = FreshCart.Common.Requests.Delete; using ResponseDTOs = FreshCart.Common.Responses;. Import only aliases used by that file. Use short qualified names such as DTOs.Tax.OrderTaxLine; do not write global:: or full namespace paths in method signatures. Keep one class per file and no leading blank lines.

All DataAnnotations length/range bounds and literal format patterns, including zero bounds, reference named ValidationLimits/ValidationPatterns or an existing policy constant. Common defaults reference ContractDefaults, ConfigurationDefaults or their domain policy. Use public localized ValidationMessages resources and ValidationKeys; decimal Range limits use invariant parsing. Property validation supplements service checks for persisted state and authorization.

Route-only writes with identifiers have operation-specific request classes under the matching HTTP verb/domain and input DTOs. Bind these with [FromRoute], map explicitly, and keep route names, authentication and ownership checks intact. Operations without request data do not require empty request classes. Multipart upload models stay in the API where IFormFile belongs; file responses remain binary.

Leave exactly one blank line between consecutive repository calls. Expand controller conversion chains into separate service-result, DTO and public-response statements. Constant declarations remain consecutive within their commented sections; the blank-line property rule does not apply to constants.

AutoMapper is pinned to 16.3.0 for .NET 8. Its license can be supplied outside source control through AUTOMAPPER_LICENSE_KEY; see https://docs.automapper.io/en/stable/License-configuration.html. Do not embed a key or suppress missing-license diagnostics. No license was purchased or activated by this refactor.

## AutoMapper migration verification — 11 December 2026

API build: zero warnings/errors. All 300 registrations validated, compiled and executed; 285 request/read/response projections checked populated fields, nested collections and paging. ASP.NET bound all 30 operation route requests without changing identifiers. OpenAPI generated 207 operations; every camel-case path parameter matched its existing URL template. Swagger uses DescribeAllParametersInCamelCase so API documentation and frontend route names agree. Validation checks covered named bounds, optional decimal values, English/French messages, normalization, trusted IDs and rejection of unregistered reverse account mappings. The static source audit covered 814 C# files. No test files, API workers, live database operations or emails were added/run; no frontend or database project changes were required for this contract-only migration.

## Direct scoped Unit of Work — 12 December 2026

- BaseService.InitialiseUnitOfWork reads only ConnectionStrings:FreshCart. Do not add organisation identifiers or organisation-specific connection lookup. All controller-facing business service operations await initialization before database work; preserve readiness error handling.
- Inject the same scoped IUnitOfWork into services and repositories. Services call BeginAsync, Save and Rollback directly. Repositories call GetConnectionAsync and pass Transaction to every Dapper command. Do not introduce WithConnectionAsync or ExecuteTransactionAsync callbacks.
- The request/job dependency-injection scope owns disposal. Do not use await using on the shared unit of work inside each service method: nested services and repositories still need that instance. await using is appropriate only where code creates and owns a standalone unit of work.
- A service workflow starts a transaction only when none exists, commits or rolls back only its own transaction, and propagates failures to the caller that owns an existing transaction. Preserve required isolation: Serializable for atomic read/write workflows and ReadCommitted for queue claims using READPAST.
- GeneratePrimaryKey delegates to Guid.NewGuid(). Keep key creation in services before inserts, with no custom timestamp, byte layout or sequence generator. Keep authentication tokens and security stamps separate.
- Write procedures return affected-state information through @Succeeded BIT OUTPUT where required, never a result set. Read the resulting entity through its separate authorized read procedure inside the same service transaction, then Guard.Found before committing. No-op commands do not need an artificial read.
- Keep nullable collection semantics in ProfileMapper: AllowNullCollections = true preserves an omitted selection separately from an explicitly empty selection.
