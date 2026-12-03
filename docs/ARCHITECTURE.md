# FreshCart Architecture Guide

This guide explains the current FreshCart solution structure and how an API request reaches SQL Server. It is written for developers who are new to the repository.

## 1. Solution at a glance

FreshCart is organized as a React frontend, an ASP.NET Core Web API, shared contracts/models, business-layer projects, data-layer projects, and a SQL Server database project.

```text
FreshCart/
├── FreshCart.sln
├── frontend/                         React + Vite application
├── database/                         Database source-of-truth pointer
└── src/
    ├── FreshCart.Api/                HTTP entry point and controllers
    ├── FreshCart.Common/             Shared model types
    ├── BusinessLayer/
    │   ├── FreshCart.IService/       Business service interfaces
    │   └── FreshCart.Service/        Service implementations and DI setup
    └── DataLayer/
        ├── FreshCart.IRepository/    Persistence interfaces
        ├── FreshCart.Repository/     SQL Server repository implementations
        └── FreshCart.Database/       SSDT database project and SQL assets
```

The active C# projects are under `src/`. The root-level `BusinessLayer` and `DataLayer` directories are not where the current `.csproj` files live; use the paths shown above when navigating or adding projects.

## 2. What belongs in each project

### `FreshCart.Api`

The API is the HTTP boundary. Controllers translate HTTP requests into service calls and translate service results into HTTP responses. `Program.cs` configures dependency injection, controllers, Swagger, and middleware.

Keep database queries and business rules out of controllers. Organize controllers by feature.

### `FreshCart.Common`

Contains shared domain models, request and response types, configuration options, and persistence contracts. Keep SQL Server implementation code in the data layer.

### `FreshCart.IService`

Contains service contracts such as `IProductService`. Controllers depend on these abstractions, which keeps HTTP code independent from business implementation details.

### `FreshCart.Service`

Contains business logic, validation, and coordination. `ProductService` validates filter IDs and delegates reads to `IProductRepository`. `DependencyInjection.cs` registers service implementations through `AddFreshCartServices()`.

### `FreshCart.IRepository`

Contains repository contracts such as `IProductRepository`. The service layer depends on these contracts instead of SQL Server details.

### `FreshCart.Repository`

Contains SQL Server data access. `ProductRepository` uses Dapper to call stored procedures with named parameters and map result rows to shared models. It does not contain inline SQL. Keep SQL execution and persistence mapping here.

### `FreshCart.Database`

The SQL Server Database Project contains schema, stored procedures, roles, user-defined types, and post-deployment scripts. Stored procedure names used by repositories are centralized in `src/DataLayer/FreshCart.Repository/StoredProcedure.cs`. It uses SSDT (`.sqlproj`) and normally builds/deploys from Visual Studio with the SQL Server Data Tools workload installed.

### `frontend`

The React/Vite entry point is `frontend/src/main.jsx`. The storefront and management screens call the API through modules under `frontend/src/apis` using `VITE_API_BASE_URL`. Setup and component conventions are in the [frontend README](../frontend/README.md).

## 3. Example request flow: list available products

The existing endpoint is `GET /api/products` with optional `shopId`, `categoryId`, and `search` query parameters.

```text
HTTP client
  -> ProductsController.GetAvailable
  -> IProductService
  -> ProductService
  -> IProductRepository
  -> ProductRepository
  -> dbo.Product_GetAvailable stored procedure
  -> SQL rows mapped to Common.Catalog.Product
  -> HTTP 200 JSON response
```

The single-product endpoint follows the same path: `GET /api/products/{productId}` calls `Product_GetById` and returns 404 when no active product is found.

## 4. Dependency injection and configuration

At startup, `Program.cs` calls `AddFreshCartServices()` to register services. It registers `IProductRepository` with a `ProductRepository` created from the `ConnectionStrings:FreshCart` setting in `src/FreshCart.Api/appsettings.json`.

For local development, update the connection string for the SQL Server instance you use. Do not commit production credentials or secrets to `appsettings.json`; use environment variables or a managed secret store for deployment.

## 5. Database files

`src/DataLayer/FreshCart.Database` currently contains:

- `Tables/` — one table definition per table-named SQL file, with its indexes in the same file.
- `Stored Procedures/` — one stored procedure per procedure-named SQL file.
- `Scripts/001_SeedRoles.sql` and `Scripts/002_GrantApplicationRolePermissions.sql` — application-role seed and SQL permission setup.
- `UserDefinedTypes/OrderItemInput.sql` — table-valued type for order-item input.
- `Scripts/Script.PostDeployment.sql` — post-deployment seed script.

`database/README.md` points to the SSDT project as the schema source of truth.

## 6. How to add another API feature

Use these layers when adding a feature:

1. Add shared model/DTO types in `FreshCart.Common` when multiple layers need them.
2. Add the service interface in `FreshCart.IService/<Feature>`.
3. Add the repository interface in `FreshCart.IRepository/<Feature>`.
4. Implement stored procedures and schema changes in `FreshCart.Database`.
5. Implement database calls in `FreshCart.Repository/<Feature>` using the repository interface and stored procedures.
6. Implement validation and business rules in `FreshCart.Service/<Feature>` using the service and repository interfaces.
7. Register the implementations in dependency injection.
8. Add a focused controller in `FreshCart.Api/Controllers` that calls the service interface.
9. Add frontend API integration and screens in `frontend` as needed.

Keep one primary class or interface per file, named after the type (for example, `IUserService.cs`, `UserService.cs`, `IUserRepository.cs`, `UserRepository.cs`, and `UsersController.cs`).

## 7. Shop access and data boundaries

FreshCart uses a shared SQL Server database with shop-scoped records. The API validates the access token and applies route-level role checks. For shop management operations, the service also checks the caller's access to the specific shop.

- **Catalog management.** Product changes use the product's shop and call the [shop access check](../src/DataLayer/FreshCart.Database/Stored%20Procedures/Shop_CanManage.sql). It allows the shop owner, an active shop member, or a platform administrator.
- **Membership management.** The [membership access check](../src/DataLayer/FreshCart.Database/Stored%20Procedures/Shop_CanManageMemberships.sql) allows editing memberships for the shop owner, an active member with the shop-level Manager role, or a platform administrator. Global roles and shop membership roles are checked at different layers.
- **Order management.** A customer order can contain one shop order per participating shop. The customer uses the order endpoints for their own order. Shop staff use the shop order endpoints within the shops they manage. See the [API reference](API_DOCUMENTATION.md#endpoints).

## 8. Build and run

Follow the [Windows setup](GETTING_STARTED.md) to publish the SQL project with SSDT, build and run the API, and connect the storefront.


## 9. Repository SQL conventions

Repositories use Dapper with CommandType.StoredProcedure. Keep procedure names in StoredProcedure.cs, add or update procedure definitions in the SSDT database project, and pass inputs as Dapper parameter objects. Do not place inline SQL statements in repository classes. Shared API/domain models remain in FreshCart.Common; don't create a second set of database-only DTOs unless a concrete mapping need arises.


## 10. Shared infrastructure in `FreshCart.Common`

The Common project now contains reusable, provider-neutral building blocks:

- `Configuration/DatabaseOptions.cs` — typed holder for the database connection string.
- `Persistence/IUnitOfWork.cs` and `IDbConnectionFactory.cs` — connection/transaction contracts shared by repository implementations.
- `Persistence/IIdGenerator.cs` and `GuidIdGenerator.cs` — creates GUIDs before inserts so a parent and related child records can share the same identifier.
- `Exceptions/ApplicationExceptions.cs` — application exception types for validation, unauthorized access, forbidden access, missing resources, and conflicts.
- `Contracts/ApiResponse.cs` — shared response envelope with HTTP status, success flag, data, localized message, trace ID, and request path.
- `Localization/` and `Resources/Errors.en.json`, `Errors.fr.json` — English/French error messages.
- `Validation/Guard.cs` — reusable null, blank, positive, non-negative, non-empty-GUID, true, and false checks.

The API exception middleware translates known application exceptions into a safe JSON error response. Unexpected exceptions are logged with a trace ID and return a generic localized 500 response; system exception details are not exposed to clients.

The concrete SQL Server connection factory and `UnitOfWork` are in `FreshCart.Repository`. Repositories receive the scoped `IUnitOfWork`, so multiple repositories resolved in one request can share its connection and active transaction. Use `BeginTransactionAsync`, pass `Transaction` into Dapper commands, then call `SaveChangesAsync`/`CommitAsync`; call `RollbackAsync` on failure. Disposing an uncommitted unit of work rolls back its active transaction.

The GUID identifies a row. The unit of work groups related writes in one transaction. Business tables use GUID primary keys and internal identity values, and foreign keys reference GUIDs. See the [architecture rules](ARCHITECTURE_RULES.md) for schema and application conventions.


Authentication setup and endpoint behavior are documented in [AUTHENTICATION.md](AUTHENTICATION.md).


## C# contract conventions

Shared requests, responses, and models use classes with public get/set properties. Validation annotations belong on request properties; JSON names and limits remain stable when a model is refactored. The service and repository projects expose interfaces, while shared DTOs such as `RazorpayOrder` live under `FreshCart.Common`. Dapper maps database rows into those classes. See the [coding and architecture rules](ARCHITECTURE_RULES.md#c-model-and-dto-conventions) and run `src/tests/Test-CodingStandards.ps1` after building the API.