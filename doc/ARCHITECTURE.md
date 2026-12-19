# Backend architecture

Describes the structure of `FreshCart-API`; the web client is described in [Frontend standards](FRONTEND_STANDARDS.md). Rules live in [AI_RULES.md](AI_RULES.md) and the detailed standards; this file explains how the pieces fit.

## Repository layout

| Path | Contents |
| --- | --- |
| `FreshCart-API/` | .NET 8 solution `FreshCart.sln`: API, business layer, data layer, shared model, SSDT database project |
| `FreshCart-UI/` | React and Vite web client |
| `doc/` | This documentation set |
| `tools/` | PowerShell and Node scripts: API start, release verification, coding-standards check, frontend build and checks, password and order-document smoke tests, the demo accounts script |
| `.github/workflows/` | CI |

## Projects

| Project | Path (under `FreshCart-API/`) | Responsibility |
| --- | --- | --- |
| `FreshCart.Api` | `API/FreshCart.Api` | Controllers, `Program.cs`, `ApiControllerBase`, middleware (`ApiExceptionMiddleware`, `ApiAuditLogMiddleware`), model-state error mapping (`Validation/ModelStateErrors.cs`), upload request classes, Swagger filter, development error logger |
| `FreshCart.IService` | `BusinessLayer/FreshCart.IService` | Service interfaces per feature, XML documented |
| `FreshCart.Service` | `BusinessLayer/FreshCart.Service` | Service implementations per feature, `Common/ServiceBase.cs`, `ICoreServices.cs` and `CoreServices.cs`, `Mapping/ProfileMapper.cs`, order PDF rendering, the Razorpay gateway, SMTP sender, background workers, `DependencyInjection.cs` |
| `FreshCart.IRepository` | `DataLayer/FreshCart.IRepository` | Repository interfaces per feature, XML documented |
| `FreshCart.Repository` | `DataLayer/FreshCart.Repository` | Stateless Dapper repositories per feature (each method takes `IUnitOfWork` first), `StoredProcedures.cs`, `StoredProcedureExecution.cs`, `Persistence/UnitOfWork.cs`, `Persistence/SqlServerConnectionFactory.cs`, `DependencyInjection.cs` |
| `FreshCart.Common` | `Model/FreshCart.Common` | Entities, DTOs, request and response models, constants, localization resources, `Guard`, validation attributes, exceptions, persistence contracts, configuration options |
| `FreshCart.Database` | `Database/FreshCart.Database` | SQL Server (SSDT) project: `Tables`, `Stored Procedures`, `Views`, `UserDefinedTypes`, `Security`, `Scripts`, post-deployment script and the `Seed` scripts it includes |

Feature folders are shared across the projects: `Auditing`, `Auth`, `Catalog`, `Inventory`, `Marketplace` (shops, branches, memberships, delivery), `Notifications`, `Operations`, `Orders`, `Reports`, `Reviews`, `Shopping` (cart, addresses, wishlists, coupons, loyalty, product alerts), `Support`, `Tax`.

Dependencies point one way:

```text
FreshCart.Api -> FreshCart.IService, FreshCart.Service and FreshCart.Repository (registration only), FreshCart.Common
FreshCart.Service -> FreshCart.IService, FreshCart.IRepository, FreshCart.Common
FreshCart.Repository -> FreshCart.IRepository, FreshCart.Common
```

Controllers never reference repositories. Repositories never reference services. The API references the implementation projects only to call `AddFreshCartServices()` (`FreshCart.Service/DependencyInjection.cs`) registers `ICoreServices`, services, the mapper, the Razorpay `HttpClient`, the email senders and the hosted workers. `AddFreshCartRepositories(connectionString)` registers repositories, `IDbConnectionFactory`, `IIdGenerator` and the keyed unit of work.

## Model families in `FreshCart.Common`

| Folder | Namespace alias | Purpose |
| --- | --- | --- |
| `Entities/<Feature>` | `Entities` | Table rows and read results; taken and returned by repositories, built and mapped by services, never seen by controllers |
| `Dto/<Feature>` | `DTOs` | What a service accepts and returns: the controller maps requests into DTOs, the service maps DTOs to entities and entities back to DTOs |
| `Requests/Get`, `Requests/Post`, `Requests/Put`, `Requests/Delete` + `<Feature>` | `GetDTOs`, `PostDTOs`, `PutDTOs`, `DeleteDTOs` | Query strings and request bodies, validated with DataAnnotations |
| `Responses/Get/<Feature>` | `ResponseDTOs` | What the API returns (`...Response`), mapped from a DTO in the controller; never an entity |
| `Contracts` | none | `ApiResponse<T>`, `ValidationApiResponse`, `PageRequest`, `PageResult<T>` |
| `Constants` | none | `ApiRoutes`, `AppRoles`, `ShopMembershipRoles`, `AppErrorCodes`, order, payment, refund and return state constants, policy and limit classes |
| `Configuration` | none | Typed options: `JwtOptions`, `SmtpOptions`, `RazorpayOptions`, `DatabaseOptions`, `ImageStorageOptions`, `PasswordRecoveryOptions`, `EmailVerificationOptions`, `OrderNotificationOptions`, `DataProtectionKeyOptions`, `BootstrapOptions` |
| `Localization`, `Resources` | none | `IErrorLocalizer`, `ErrorLocalizer`, `Errors.en.json`, `Errors.fr.json`, `ValidationMessages` resources |
| `Validation` | none | `Guard` (`Found`, `ThrowIf`, `ThrowIfNot`, `ThrowIfNull`, `IsTrue`, `IsFalse`, `NotNull` and friends), `LookupQuery`, `OptionalPhoneAttribute` |
| `Exceptions` | none | `AppException` and `ValidationAppException` (400), `UnauthorizedAppException` (401), `ForbiddenAppException` (403), `NotFoundAppException` (404), `ConflictAppException` (409), `PaymentUnavailableAppException`, `ServiceUnavailableAppException`, `ConfigurationAppException` |
| `Persistence` | none | `IUnitOfWork`, `UnitOfWorkKeys`, `IDbConnectionFactory`, `IIdGenerator`, `GuidIdGenerator` |

## Roles and shop access

Application roles are `Customer`, `ShopOwner`, `ShopStaff` and `PlatformAdmin` (`AppRoles`, seeded by the database). Shop membership roles are `Staff` and `Manager` (`ShopMembershipRoles`); they are separate from application roles. Authorization is two layers: the JWT role check on the endpoint, then a service check of the caller's access to the specific shop through `Shop_CanManage` and `Shop_CanManageMemberships` (shop owner, active member, or platform administrator; memberships also need the Manager role). A global `FallbackPolicy` requires an authenticated user, so public endpoints state `[AllowAnonymous]`.

## One request, end to end

```text
HTTP -> Controller -> Service -> Repository (Dapper) -> stored procedure -> table
         request->DTO   DTO<->entity   unit of work first
```

Example: create a category (`POST` on the categories route).

1. **Controller** `CategoriesController` binds a `PostDTOs.Catalog.CreateCategoryRequest`. Model binding runs its DataAnnotations; an invalid body never reaches the action and answers `400` with field errors. The action maps the request to a `DTOs.Catalog.CategoryInput` and calls `ICategoryService.CreateAsync` inside the standard `try` / `catch (AppException)` / `catch (Exception)`.
2. **Service** `CategoryService` (derives from `ServiceBase`) opens its own unit of work with `InitialiseUnitOfWork(IsolationLevel.Serializable)`, maps the DTO to an entity, takes the key from `unitOfWork.GeneratePrimaryKey()`, checks the slug and parent with `Guard` and typed exceptions, calls the repository with the unit of work as first argument, reads the saved row through a separate procedure, calls `Save()` (or `Rollback()` in `catch`) and returns a `DTOs.Catalog.Category`.
3. **Repository** `CategoryRepository` is stateless. It calls `StoredProcedures.CatalogCategoryCreate` with `CommandType.StoredProcedure`, parameters one per line, on `unitOfWork.Connection` with `transaction: unitOfWork.Transaction`.
4. **Procedure** `dbo.Category_Create` inserts one row into `dbo.Categories` with the audit columns and reports success through its `@Succeeded` output parameter; it holds no business rule.
5. The controller maps the DTO to a `ResponseDTOs.Get.Catalog.CategoryResponse` and returns `201 Created` (or `200 OK`) in the `ApiResponse<T>` envelope.

Checkout is the largest workflow. `OrderService` prepares a quote (cart or `DirectPurchaseService` for Buy now), `CheckoutAttemptService` claims a persisted request identity so replays are safe, the order, one shop order per participating shop, order items, stock movements, coupon or loyalty use, invoice document and payment record are written in one serializable unit of work (`OrderService` passes it to the tax, coupon, loyalty, document and notification overloads that take `IUnitOfWork` first), and Razorpay payment creation, emails and notifications happen after the commit. `PaymentReconciliationWorker` and `PaymentRecoveryService` settle uncertain payments.

## Dependency injection

`AddFreshCartServices()` (`FreshCart.Service/DependencyInjection.cs`) registers `ICoreServices`, services, the mapper, the Razorpay `HttpClient`, the email senders and the hosted workers. `AddFreshCartRepositories(connectionString)` registers repositories, `IDbConnectionFactory`, `IIdGenerator` and the keyed unit of work.

| Type | Lifetime |
| --- | --- |
| Services (`I...Service`) | `AddScoped` |
| Repositories (`I...Repository`) | `AddTransient`; stateless |
| `IUnitOfWork` | `AddKeyedTransient` with key `UnitOfWorkKeys.Operation`; resolved only through `ICoreServices.CreateUnitOfWork()`, one new instance per service method |
| `ICoreServices` (`CoreServices`) | `AddTransient` |
| `IDbConnectionFactory`, `IIdGenerator`, `DatabaseOptions`, `IErrorLocalizer` | `AddSingleton` |
| `IPasswordHasher` | ASP.NET Core Identity hasher |
| `IMapper` | `AddFreshCartMappings()` with `ProfileMapper` (scoped mapper, singleton configuration); `AssertConfigurationIsValid()` runs at start |
| Workers | `OrderEmailWorker`, `PaymentReconciliationWorker`, `LoyaltyWorker`, `ProductAlertWorker` as hosted services; each creates a scope per iteration |

## Cross-cutting pieces

| Concern | Where |
| --- | --- |
| Database connection | `ConnectionStrings:FreshCart` (`DatabaseOptions.ConnectionName`), read by `ServiceBase.InitialiseUnitOfWork` and `Program.cs` |
| Error envelope | `ApiControllerBase.CreateSuccessResponse` / `CreateErrorResponse` / `CreateInternalErrorResponse`; `ApiExceptionMiddleware` as backstop; invalid bodies through `InvalidModelStateResponseFactory` in `Program.cs` returning `ValidationApiResponse` |
| Authentication | JWT bearer access tokens (`JwtTokenService`), opaque refresh tokens stored as SHA-256 hashes and rotated on refresh, session ids and a security stamp checked on every request (`AccountSecurityService`, `PasswordService`), password-endpoint rate limiting (`PasswordPolicy.RateLimitPolicy`) |
| Audit | `ApiAuditLogMiddleware` and `AuditLogService` write `AuditLogs` rows; administrators search them |
| Language | Request culture from `Accept-Language`: `en` (default) and `fr` |
| Account emails | `AccountEmailService` with `SmtpEmailSender`: welcome, verification and password-reset links built from `PasswordRecovery:ResetUrl` and `EmailVerification:VerifyUrl`; sent after commit |
| Order emails | `OrderNotificationService` queues `OrderEmails` rows; `OrderEmailWorker` claims, sends and retries them; administrators see delivery history |
| In-app notifications | `NotificationService`, `Notifications` table, product alerts through `Notification_CreateProductAlert` |
| Payments | `RazorpayGateway` (order creation, signature checks), `Purchase_*` procedures for checkout attempts, webhook events and reconciliation, COD receipts confirmed by an administrator |
| Order documents | `OrderDocumentService`, `OrderPdfRenderer` (PDFsharp-MigraDoc), numbered invoice revisions in `OrderRevisions` and `OrderDocuments`, view `OrderDocumentCurrent` |
| Tax | `TaxService`: product HSN and GST rate, branch seller GSTIN and delivery SAC; prices include GST |
| Loyalty | `LoyaltyService`, append-only `LoyaltyLedger`, per-shop `ShopLoyaltyPrograms` settings, `LoyaltyWorker` credits points after delivery |
| Product alerts | `ProductAlertService`, `ProductAlertWorker`, view `ProductAlertState`, optional `ShoppingSuggestionService` |
| Images | `ProductImageService` and `LocalProductImageStorage` under `ImageStorage:Directory`, served from `/uploads`; profile pictures through `ProfilePictureService` |
| Reports | `ReportService`, `OperationsCsv`, `ReportCsv`: shop and platform sales, popular products, low stock, operations and slot utilisation with CSV export |
| Swagger | Development only; XML docs of the API project; `AuthorizeOperationFilter` |
| Health | `health/live` and `health/ready` (`ReadinessController`); `api/readiness` shop and schema readiness checks |
