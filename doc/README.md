# Development guide

Applies to everyone (people and AI assistants) changing code under `FreshCart-API` (the API and database), `FreshCart-UI` (the web client) or `tools` (scripts). Read this file before planning or editing. The standards follow the DineOps conventions, adapted to FreshCart's project names, its multi-shop marketplace domain and its existing schema.

## Start here

1. Read the [mandatory implementation rules](AI_RULES.md).
2. Read [Requirement details](REQUIREMENT_DETAILS.md) for what the product must do, and the [implementation plan](IMPLEMENTATION_PLAN.md) for what is still open.
3. Read the documents for the areas you will change:

| Work | Required context |
| --- | --- |
| Projects, layers, request flow, DI, background workers | [Architecture](ARCHITECTURE.md) |
| Controllers, routes, the endpoint groups, request/response models, status messages, constants, logging | [API coding standards](API_CODING_STANDARDS.md) |
| Services, business rules, roles and shop access, checkout, payments, refunds, dates | [Service standards](SERVICE_STANDARDS.md) |
| Unit of work per service method, transactions, isolation, primary keys, joining another service's transaction | [Unit of work](UNIT_OF_WORK.md) |
| Dapper calls, table-valued parameters, the `StoredProcedures` catalog | [Repository standards](REPOSITORY_STANDARDS.md) |
| Tables, keys, audit columns, procedures, seed scripts, the database project | [SQL coding standards](SQL_CODING_STANDARDS.md) |
| Dropdown options, list filtering, one job per page, modals | [Dropdowns, lists and pages](DROPDOWNS_LISTS_PAGES_DESIGN.md) |
| Web client: structure, design system, pages, modals, forms, field messages, dropdowns, empty data, error page | [Frontend standards](FRONTEND_STANDARDS.md) |
| DataAnnotations, Guard, exceptions, localized messages | [Validation and errors](VALIDATION_AND_ERRORS.md) |
| Request, DTO, entity and response mapping flow, AutoMapper profile, model families, deliberate exceptions | [Mapping](MAPPING.md) |
| What is still open and the deliberate differences | [Migration plan](MIGRATION_PLAN.md) |
| Local setup, fresh database, demo data, build, `tools/Test-CodingStandards.ps1`, verification, publishing | [Build and test](BUILD_AND_TEST.md) |

4. Inspect two or three sibling implementations before writing a new one. Trace the controller, service, repository, stored procedure and table before changing behaviour.
5. Before handing off, complete the [pre-PR checklist](PRE_PR_CHECKLIST.md).

## Reference code

The pattern comes from DineOps. When an example here is unclear, read the FreshCart file first, then the DineOps original.

| Layer | FreshCart (under `FreshCart-API/`, except the web client) | DineOps reference |
| --- | --- | --- |
| Controller | `API/FreshCart.Api/Controllers/ApiControllerBase.cs`, `ProductsController.cs`, `CategoriesController.cs` | `DineOps-API/DineOps.Api/Controllers` |
| Service | `BusinessLayer/FreshCart.Service/Catalog/CategoryService.cs`, `Common/ServiceBase.cs`, `Common/ICoreServices.cs` | `DineOps-API/BusinessLayer/DineOps.Service` |
| Repository | `DataLayer/FreshCart.Repository/Catalog/CategoryRepository.cs`, `StoredProcedures.cs` | `DineOps-API/DataLayer/DineOps.Repository` |
| Unit of work | `DataLayer/FreshCart.Repository/Persistence/UnitOfWork.cs` | `DineOps.Repository/Persistence/UnitOfWork.cs` |
| Guard | `Model/FreshCart.Common/Validation/Guard.cs` | `DineOps.Common/Validation/Guard.cs` |
| Mapping | `BusinessLayer/FreshCart.Service/Mapping/ProfileMapper.cs`, `MappingRegistration.cs` | `DineOps.Service/Mapping` |
| Database | `Database/FreshCart.Database` | `DineOps-API/Database` |
| Web client | `FreshCart-UI/src` (`AppRoutes.jsx`, `config/routes.js`, `pages`, `components`, `forms`) | `DineOps-UI/src` |

## Resolving conflicts

Explicit task instructions take precedence over this guide. Within the guide, [AI_RULES.md](AI_RULES.md) governs general behaviour and each detailed standard governs its own area. Examples illustrate rules; they do not override them.

New code follows the standards. The few open items and deliberate exceptions are listed in the [migration plan](MIGRATION_PLAN.md); do not refactor unrelated code inside a feature change. Preserve authorization, financial history (orders, payments, refunds, invoices, loyalty ledger), transaction boundaries and API contracts.

## Maintaining the guide

Keep each rule in the one document that owns it and link to it from elsewhere. Update the rule and its examples in the same change. Record the reason for a convention change in the PR description. Connection strings, secrets and personal notes never go in these files.

Files are written with CRLF line endings (`.gitattributes`: `* text=auto eol=crlf`).
