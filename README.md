# FreshCart

FreshCart is a multi-shop fresh-produce marketplace: a React and Vite web client, an ASP.NET Core 8 API and a SQL Server database.

- Customers browse the catalog, manage addresses, wishlists and a cart, check out from one or more shops (cash on delivery or Razorpay), track orders, and request refunds, returns or support.
- Shop owners and authorized staff manage their shops' catalog, stock, delivery coverage, coupons, loyalty and orders.
- Platform administrators approve shops and manage accounts, categories, reports, refunds, disputes and moderation.

## Repository layout

| Folder | Contents |
| --- | --- |
| [`FreshCart-API`](FreshCart-API/) | .NET 8 solution: API, business layer, data layer, shared model and the SQL Server (SSDT) database project |
| [`FreshCart-UI`](FreshCart-UI/) | React web client (responsive, light and dark themes, English, French, Hindi and Marathi) |
| [`doc`](doc/README.md) | Development guide: rules, architecture, standards, requirements, plans |
| [`tools`](tools/) | Scripts: start the API, release verification, coding-standards check, frontend build and checks, demo data |

## Run locally on Windows

New to the project? Follow the numbered [Quick start: run locally on SQL Server](doc/BUILD_AND_TEST.md#quick-start-run-locally-on-sql-server): database, the two secrets, API, demo data, web client and the common errors.

Create the database and configure the API as described in [Build and test](doc/BUILD_AND_TEST.md), then open two PowerShell terminals at the repository root:

```powershell
# Terminal 1: API (Swagger at http://localhost:5089/swagger)
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj --urls http://localhost:5089
```

```powershell
# Terminal 2: web client at http://localhost:5173
npm --prefix FreshCart-UI ci
npm --prefix FreshCart-UI run dev
```

To load dummy demo accounts and data for testing, run `tools/Initialize-FreshCartDemo.ps1` (it needs `-ApiBaseUrl`, `-Server`, `-Database` and `-Password`) against a development database with the API running (see [Demo data](doc/BUILD_AND_TEST.md#demo-data)). `tools/Start-Api.ps1` still assumes the old folder layout; see the [migration plan](doc/MIGRATION_PLAN.md).

## Documentation

- [Development guide](doc/README.md): start here, then the [mandatory rules](doc/AI_RULES.md) and [architecture](doc/ARCHITECTURE.md)
- [Build and test](doc/BUILD_AND_TEST.md): fresh database, configuration, build, run, verification, publishing
- Standards: [API](doc/API_CODING_STANDARDS.md), [services](doc/SERVICE_STANDARDS.md), [unit of work](doc/UNIT_OF_WORK.md), [repositories](doc/REPOSITORY_STANDARDS.md), [SQL](doc/SQL_CODING_STANDARDS.md), [validation and errors](doc/VALIDATION_AND_ERRORS.md), [mapping](doc/MAPPING.md), [frontend](doc/FRONTEND_STANDARDS.md), [lists and pages](doc/DROPDOWNS_LISTS_PAGES_DESIGN.md)
- [Requirement details](doc/REQUIREMENT_DETAILS.md), [Implementation plan](doc/IMPLEMENTATION_PLAN.md), [Migration plan](doc/MIGRATION_PLAN.md), [Pre-PR checklist](doc/PRE_PR_CHECKLIST.md)
- [Development instructions](AGENTS.md)

Text files use CRLF line endings; see the repository `.gitattributes`.
