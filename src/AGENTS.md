# FreshCart implementation instructions

Read docs/CODING_STANDARDS.md, ../docs/ARCHITECTURE_RULES.md and ../docs/FRONTEND_ARCHITECTURE_RULES.md before changing this project. The user's latest requirements override older conflicting documentation.

- Exactly one class per file, including exceptions, helpers and procedure constants. No nested class containers. Classes use get/set binding properties; no records/init DTOs.
- Named methods use block bodies. Keep one blank line between properties and methods, and between preparation/guards/loops and return statements. Use readable multiline C#, SQL and JSX. Preserve CRLF.
- Leave exactly one blank line between consecutive repository calls, including awaited reads, writes and not-found guards. Keep each call on its own statement; do not change call order, authorization or transaction boundaries.
- Service/repository interfaces and controller actions need summary, all param/typeparam tags and a meaningful returns tag for non-void methods. Controller actions declare bindings and response codes and retain standard error handling.
- Request property validation uses public localized ValidationMessages resources and ValidationKeys constants. Preserve service checks for existence, permissions, stock/capacity, balance, transitions and concurrency. Guard.Found is the standard persisted-entity not-found check.
- Use dedicated per-operation request classes organized by HTTP verb/domain, persistence entities, intermediate DTOs, explicit mappers and response allowlists. Do not expose entities as API responses.
- Generate fresh row IDs in services with IUnitOfWork.CreatePrimaryKey(); pass them to repositories and procedures. Keep row IDs independent of foreign keys.
- Each write stored procedure performs one write to one table, without a follow-up SELECT. Use a separate read procedure where refreshed data is required, coordinated by the service transaction. Preserve affected-row checks, locking and idempotency when migrating existing code.
- Procedure parameter, INSERT-target and VALUES lists are multiline. SQL keywords are uppercase. Declare active soft-delete filtering once (DECLARE @IsDeleted BIT = 0) and use the variable in predicates. Each seed/migration file targets one table.
- Stable protocol/technical values belong in constants/enums. Editable dropdowns belong in persisted lookup tables with their own seed scripts and authorized APIs. Historical order/accounting policy must remain reproducible.
- Identity table names have no AspNet prefix. Do not deploy the renamed schema to an old database without reviewing docs/migrations/identity-table-names/README.md. No live database migration is implicitly authorized by a build task.
- Do not add test files unless requested. Validate changes with appropriate API, frontend and SSDT builds and static checks. Report live-workflow verification separately; compilation is not proof of deployed behavior.
- Finish the remaining structural migrations recorded in docs/CODING_STANDARDS.md before starting another product feature. Do not claim repository-wide behavioral conformance merely because formatting passes.


## Configured mapping and procedure catalog — 11 December 2026

Use one central Mapster IRegister class named ProfileMapper under FreshCart.Service/Mapping/ProfileMapper.cs, with commented domain sections. Do not create separate mapping-profile classes. Register application-owned TypeAdapterConfig and the scoped IMapper through AddFreshCartMappings. Explicit mappings are required and compiled at startup. Use Map/Ignore rules for renamed or service-owned fields and allowlist public destinations. Do not use GlobalSettings, reverse-map account inputs, map onto tracked entities or assign roles/ownership/balance from requests. Services provide localized descriptions and authorized roles after mapping to the DTO. Loyalty and managed-user response flows now use entity/read-model → DTO → response rules in ProfileMapper; other domains remain incremental migrations.

Per the latest user instruction, keep all stored procedure name constants in DataLayer/FreshCart.Repository/StoredProcedure.cs: exactly one class, commented domain sections, no nested classes, no duplicate domain catalogs. This supersedes earlier guidance to use domain-specific *Procedures.cs files. SQL definitions stay one procedure per SQL file.


The latest mapping convention is a single ProfileMapper class containing all mappings, grouped with domain comments. MappingRegistration only configures dependency injection and startup compilation; mapping rules must not be duplicated there or in services. This supersedes earlier domain-profile guidance.

Constant catalogs: keep const declarations consecutive, with no blank lines between constants and no blank line after the section comment. Separate domain sections with one blank line. Property spacing does not apply to constants.
