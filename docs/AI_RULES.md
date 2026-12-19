# FreshCart implementation rules

These rules adapt the DineOps AI_RULES and supporting standards to FreshCart. Read [the alignment record](STANDARDS_ALIGNMENT.md) for legacy differences. Apply these rules to new or migrated code and migrate existing behavior in focused, reviewed phases.

## Layers and data access

1. Services own business rules, ownership, authorization, workflow decisions and transactions. Controllers bind requests, map contracts, call one service operation and return the response envelope.
2. Repositories are stateless and use Dapper with named stored procedures only. Keep all procedure names in the single StoredProcedure catalog. Use one parameter per line.
3. A service owns its unit of work. The target lifecycle opens a service-owned unit of work at the start of each public operation and passes it to each repository call. Writes save explicitly and roll back on failure. Repositories never create or dispose it. Existing shared scoped transactions require a coordinated migration to preserve nested workflow atomicity.
4. Generate each new row ID through GeneratePrimaryKey in the service. Keep foreign keys independent. Fetch remote data before opening a transaction and send external notifications after a successful commit.
5. Keep controllers, services and repositories free of CancellationToken parameters in the target design. Background workers may use the host stopping token for their own loops.
6. Inject feature interfaces directly. Register them with the application service registration. Do not add feature dependencies to shared base classes.

## SQL

7. Keep one table or procedure per named SQL file and include each object once in the SQL project. Keep indexes with the owning table. Use one focused read or one write to one table per procedure.
8. Use uppercase SQL keywords and types, bracketed schema and object names, named constraints and multiline parameters, columns and predicates. Declare comparison flags once at the start of a procedure.
9. Use GUID Id as the nonclustered primary key and an identity InternalId with a unique clustered index. Use INT unless the volume warrants BIGINT. Fixed enum lookup tables may use an INT Id. Reference GUID Id in named table-level foreign keys.
10. Add CreatedBy, CreatedAtUtc and CreatedAtLocal to tables. Editable rows also have UpdatedBy, UpdatedAtUtc and UpdatedAtLocal. Use IsDeleted, DeletedBy, DeletedAtUtc and DeletedAtLocal for soft deletion. Use the application clock for paired UTC and local timestamps.
11. Filter every read and update for live rows. Soft delete with UPDATE, and use filtered unique indexes for reusable business keys. Check child references in the service before deletion. Keep constraints for integrity.
12. SQL does not own transactions, messages or multi-step business workflows. Write procedures do not return a follow-up result set. Read updated data through a separate procedure in the service transaction.
13. Paged reads take search, sort, direction, offset and page size. Return the count and page separately. Use CASE for allowed sort fields and a deterministic default order. Seed one table per script and keep deployment orchestration separate.
14. Rehearse schema changes against a restored database. Review the deployment plan and backups before publishing. Never treat a source build as a database migration.

## Contracts and errors

15. Use one type per file, block-bodied methods, readable spacing and complete XML documentation on interfaces, controller actions and private helpers. Keep private helpers after public members.
16. Validate request shape with DataAnnotations and named limits and localized resources. Enforce persisted state, ownership, concurrency and transitions in services with shared guards.
17. Use localized message keys in English and French. Return a consistent status, success, code, message, data and trace envelope. Use typed errors for missing, forbidden and conflicting resources. Log unexpected failures with structured fields and safe trace information.
18. Keep entities limited to table columns. Map request, entity, DTO and response families at their boundaries with the central ProfileMapper. Use explicit mapping and ignore service-owned or sensitive fields. Never expose persistence entities directly.
19. Use enums or constants for code-owned values. Persist editable dropdown values in domain lookup tables and expose authorized options endpoints. Preserve historical financial and policy values.

## Frontend

20. Give each page one job. Keep routes and API paths in shared catalogs. Use separate routes for substantial create and edit workflows. Keep small confirmations in dialogs.
21. Use shared resource hooks for reads. Server-page, search and sort lists through a shared page query. Retain rows during refresh and display a loading indicator. Use full options endpoints for pickers.
22. Use shared tables, searchable Select controls, ValidatedForm and field messages. Show a consistent empty state. Route initial page-load failures to the error page with retry and home actions. Keep later refresh errors on the page.
23. Add all new user-facing strings to both translation catalogs. Display localized API messages as returned. Keep controls keyboard accessible, touch sized and usable on narrow screens.
24. Build the frontend and check changed pages in desktop and mobile browsers. Check forms, empty states, filters, dropdown search, error handling and horizontal overflow.

## Completion

25. Review the diff, preserve unrelated edits, use CRLF and check whitespace. Build affected projects and validate SQL with the database project. Verify changed workflows against a restored or disposable database. Record any checks that could not be performed.
