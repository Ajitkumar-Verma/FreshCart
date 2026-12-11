# FreshCart implementation instructions

Read docs/CODING_STANDARDS.md, ../docs/ARCHITECTURE_RULES.md and ../docs/FRONTEND_ARCHITECTURE_RULES.md before changing this project. The user's latest requirements override older conflicting documentation.

- Exactly one class per file, including exceptions, helpers and procedure constants. No nested class containers. Classes use get/set binding properties; no records/init DTOs.
- Named methods use block bodies. Keep one blank line between properties and methods, and between preparation/guards/loops and return statements. Use readable multiline C#, SQL and JSX. Preserve CRLF.
- Leave exactly one blank line between consecutive repository calls, including awaited reads, writes and not-found guards. Keep each call on its own statement; do not change call order, authorization or transaction boundaries.
- Service/repository interfaces and controller actions need summary, all param/typeparam tags and a meaningful returns tag for non-void methods. Controller actions declare bindings and response codes and retain standard error handling.
- Request property validation uses public localized ValidationMessages resources and ValidationKeys constants. Preserve service checks for existence, permissions, stock/capacity, balance, transitions and concurrency. Guard.Found is the standard persisted-entity not-found check.
- Use dedicated per-operation request classes organized by HTTP verb/domain, persistence entities, intermediate DTOs, explicit mappers and response allowlists. Do not expose entities as API responses.
- Generate fresh row IDs in services with IUnitOfWork.GeneratePrimaryKey(); pass them to repositories and procedures. Keep row IDs independent of foreign keys.
- Each write stored procedure performs one write to one table, without a follow-up SELECT. Use a separate read procedure where refreshed data is required, coordinated by the service transaction. Preserve affected-row checks, locking and idempotency when migrating existing code.
- Procedure parameter, INSERT-target and VALUES lists are multiline. SQL keywords are uppercase. Declare active soft-delete filtering once (DECLARE @IsDeleted BIT = 0) and use the variable in predicates. Each seed/migration file targets one table.
- Stable protocol/technical values belong in constants/enums. Editable dropdowns belong in persisted lookup tables with their own seed scripts and authorized APIs. Historical order/accounting policy must remain reproducible.
- Identity table names have no AspNet prefix. Do not deploy the renamed schema to an old database without reviewing docs/migrations/identity-table-names/README.md. No live database migration is implicitly authorized by a build task.
- Do not add test files unless requested. Validate changes with appropriate API, frontend and SSDT builds and static checks. Report live-workflow verification separately; compilation is not proof of deployed behavior.
- Finish the remaining structural migrations recorded in docs/CODING_STANDARDS.md before starting another product feature. Do not claim repository-wide behavioral conformance merely because formatting passes.


## Configured mapping and procedure catalog — 11 December 2026

Use one central AutoMapper Profile named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, grouped by domain comments. Define CreateMap<TSource, TDestination>(MemberList.Destination) with ForMember/MapFrom for mapped fields and ForMember/Ignore for service-owned or excluded fields. MappingRegistration configures the singleton IConfigurationProvider and scoped IMapper; the API validates and compiles the configuration at startup. Do not create separate domain profiles, use static global mappers, duplicate rules in services, map onto tracked entities, or reverse-map account, ownership or financial fields from requests. Services retain permissions, identity generation, transactions, pricing and localized descriptions; controllers project application DTOs to public responses.

Per the latest user instruction, keep all stored procedure name constants in DataLayer/FreshCart.Repository/StoredProcedure.cs: exactly one class, commented domain sections, no nested classes, no duplicate domain catalogs. This supersedes earlier guidance to use domain-specific *Procedures.cs files. SQL definitions stay one procedure per SQL file.


The latest mapping convention is a single AutoMapper ProfileMapper class containing all mappings, grouped with domain comments. MappingRegistration only configures dependency injection and startup compilation; mapping rules must not be duplicated there or in services. This supersedes earlier domain-profile guidance.

Constant catalogs: keep const declarations consecutive, with no blank lines between constants and no blank line after the section comment. Separate domain sections with one blank line. Property spacing does not apply to constants.

## Contract mapping conventions — 11 December 2026

Use one central AutoMapper Profile named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, grouped by domain comments. Define CreateMap<TSource, TDestination>(MemberList.Destination) with ForMember/MapFrom for mapped fields and ForMember/Ignore for service-owned or excluded fields. MappingRegistration configures the singleton IConfigurationProvider and scoped IMapper; the API validates and compiles the configuration at startup. Do not create separate domain profiles, use static global mappers, duplicate rules in services, map onto tracked entities, or reverse-map account, ownership or financial fields from requests. Services retain permissions, identity generation, transactions, pricing and localized descriptions; controllers project application DTOs to public responses.

Class/file names do not end in Dto or Entity. Namespaces distinguish layers: using DTOs = FreshCart.Common.Dto; using Entities = FreshCart.Common.Entities; using GetDTOs = FreshCart.Common.Requests.Get; using PostDTOs = FreshCart.Common.Requests.Post; using PutDTOs = FreshCart.Common.Requests.Put; using DeleteDTOs = FreshCart.Common.Requests.Delete; using ResponseDTOs = FreshCart.Common.Responses;. Import only aliases used by that file. Use short qualified names such as DTOs.Tax.OrderTaxLine; do not write global:: or full namespace paths in method signatures. Keep one class per file and no leading blank lines.

All DataAnnotations length/range bounds and literal format patterns, including zero bounds, reference named ValidationLimits/ValidationPatterns or an existing policy constant. Common defaults reference ContractDefaults, ConfigurationDefaults or their domain policy. Use public localized ValidationMessages resources and ValidationKeys; decimal Range limits use invariant parsing. Property validation supplements service checks for persisted state and authorization.

Route-only writes with identifiers have operation-specific request classes under the matching HTTP verb/domain and input DTOs. Bind these with [FromRoute], map explicitly, and keep route names, authentication and ownership checks intact. Operations without request data do not require empty request classes. Multipart upload models stay in the API where IFormFile belongs; file responses remain binary.

Leave exactly one blank line between consecutive repository calls. Expand controller conversion chains into separate service-result, DTO and public-response statements. Constant declarations remain consecutive within their commented sections; the blank-line property rule does not apply to constants.

AutoMapper is pinned to 16.3.0 for .NET 8. Its license can be supplied outside source control through AUTOMAPPER_LICENSE_KEY; see https://docs.automapper.io/en/stable/License-configuration.html. Do not embed a key or suppress missing-license diagnostics. No license was purchased or activated by this refactor.

## Direct scoped Unit of Work — 12 December 2026

- BaseService.InitialiseUnitOfWork reads only ConnectionStrings:FreshCart. Do not add organisation identifiers or organisation-specific connection lookup. All controller-facing business service operations await initialization before database work; preserve readiness error handling.
- Inject the same scoped IUnitOfWork into services and repositories. Services call BeginAsync, Save and Rollback directly. Repositories call GetConnectionAsync and pass Transaction to every Dapper command. Do not introduce WithConnectionAsync or ExecuteTransactionAsync callbacks.
- The request/job dependency-injection scope owns disposal. Do not use await using on the shared unit of work inside each service method: nested services and repositories still need that instance. await using is appropriate only where code creates and owns a standalone unit of work.
- A service workflow starts a transaction only when none exists, commits or rolls back only its own transaction, and propagates failures to the caller that owns an existing transaction. Preserve required isolation: Serializable for atomic read/write workflows and ReadCommitted for queue claims using READPAST.
- GeneratePrimaryKey delegates to Guid.NewGuid(). Keep key creation in services before inserts, with no custom timestamp, byte layout or sequence generator. Keep authentication tokens and security stamps separate.
- Write procedures return affected-state information through @Succeeded BIT OUTPUT where required, never a result set. Read the resulting entity through its separate authorized read procedure inside the same service transaction, then Guard.Found before committing. No-op commands do not need an artificial read.
- Keep nullable collection semantics in ProfileMapper: AllowNullCollections = true preserves an omitted selection separately from an explicitly empty selection.
