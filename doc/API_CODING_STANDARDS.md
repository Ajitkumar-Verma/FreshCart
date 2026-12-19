# API coding standards

Read with the [mandatory rules](AI_RULES.md). Covers controllers, routes, the endpoint groups, request and response models, status messages, constants, naming and logging.

## Naming and layout

- PascalCase for types, methods and properties; camelCase for parameters and locals; `_camelCase` for private fields.
- Names say what a type does: `CategoryService`, `ICategoryRepository`, `CategoriesController`.
- One type per file. A folder per feature in every project (`Catalog/`, `Orders/`, `Shopping/`, `Marketplace/`).
- Order in a class: fields, constructor, public members, private members. Blank line between members.
- Usings grouped: framework, packages, then `FreshCart.*`, then aliases.
- Block-bodied methods (`{ return ...; }`).

## Method spacing

Apply to every controller, service and repository method. Use one blank line between distinct steps, including before an `if` block after setup, between validation and database work, and before a return after a call. Put one blank line between consecutive awaited calls. Do not insert a blank line after every statement.

## Namespace aliases

Alias model families, never single types:

```csharp
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using ResponseDTOs = FreshCart.Common.Responses;
```

Then write the feature folder at each use: `PostDTOs.Catalog.X`, `DTOs.Catalog.CategoryInput`, `ResponseDTOs.Get.Catalog.CategoryResponse`. Include only the aliases the file uses (`GetDTOs` and `DeleteDTOs` follow the same pattern). Controllers use `DTOs`, the request aliases and `ResponseDTOs`; they never alias `Entities`.

## Controllers

- Derive from `ApiControllerBase` (it takes `IErrorLocalizer` and `ILogger`); `[ApiController]` and `[Route(ApiRoutes.X)]` on the class. Route strings live in `ApiRoutes`.
- State access on every action: `[AllowAnonymous]`, `[Authorize]` or `[Authorize(Roles = AppRoles.X)]`. The global fallback policy already requires an authenticated user.
- Inject the feature service, `IErrorLocalizer`, `ILogger<T>` and `IMapper` with a primary constructor.
- One HTTP verb attribute per action with its route constant.
- Bind explicitly: `[FromBody]`, `[FromRoute]`, `[FromQuery]`, `[FromForm]`.
- `[ProducesResponseType]` for every status the action can return, with `ApiResponse<T>` types.
- Every action is `try` → `catch (AppException)` → `CreateErrorResponse`, `catch (Exception)` → `CreateInternalErrorResponse`.
- Use `StatusCodes.StatusXxx` constants, never bare numbers.
- Map the request (`Get`, `Post`, `Put` or `Delete` request class) to the service DTO in the controller with `mapper.Map<TRequest, TDto>`; a service never sees a request class. The service returns a DTO; map it to a `ResponseDTOs.Get...Response` in the controller. A controller never references `FreshCart.Common.Entities` and never returns an entity (the standards script rejects it). See [Mapping](MAPPING.md).
- Read the actor id from the validated claims (`GetActorId()`), never from the request body.
- Responses that carry private data set `Cache-Control: private, no-store` (`HttpResponsePolicy.PrivateNoStore`).
- The password-recovery and authentication endpoints that need it use the rate-limit policy `PasswordPolicy.RateLimitPolicy`.
- **No `CancellationToken` parameter** on actions, services or repositories. The only cancellation left is the host's `stoppingToken` in the background workers, the `/health/ready` timeout and the Razorpay HTTP timeouts. Some actions begin their `catch` list with `catch (OperationCanceledException) { throw; }`; it is allowed but not required.

```csharp
/// <summary>Returns active categories in display order.</summary>
/// <response code="200">Returns active categories.</response>
/// <response code="500">The server could not retrieve categories.</response>
/// <returns>The operation result.</returns>
[AllowAnonymous]
[HttpGet]
[ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.CategoryResponse>>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> GetAll()
{
    try
    {
        var serviceResult = await categories.GetAllAsync();
        var response = mapper.Map<IReadOnlyList<DTOs.Catalog.Category>, IReadOnlyList<ResponseDTOs.Get.Catalog.CategoryResponse>>(serviceResult);

        return CreateSuccessResponse(response);
    }
    catch (AppException exception)
    {
        return CreateErrorResponse(exception);
    }
    catch (Exception exception)
    {
        return CreateInternalErrorResponse(exception);
    }
}
```

`CreateInternalErrorResponse` logs the exception once with the trace id and returns a generic localized `500`. Never return `exception.Message` of an unexpected exception to the caller.

## Lists

Lists that can grow are paged, searched and sorted by the API:

- Shared query model: `PageRequest` (`page` from 1, `pageSize` 1–`PagingPolicy.MaximumSize` (100), default 20, `query` up to 160 characters); `SortablePageRequest : PageRequest` adds `sort` (up to 40 characters) and `direction` (`asc` or `desc`, any case). The feature adds its own filters. An unknown sort, direction, page or page size is a `400` (the page, size, query length and direction by DataAnnotations with the field under `errors`; the sort key by the service as `invalid_sort`).
- The answer is `PageResult<T>`: `items`, `page`, `pageSize`, `hasMore` and `totalCount` (all rows matching the search; `hasMore` is `page * pageSize < totalCount`). The four older paged endpoints (products, my orders, order search, member candidates) answer `totalCount` 0 and rely on `hasMore`; moving each to the full contract is part of [migration plan](MIGRATION_PLAN.md) item 4.
- Every list keeps its unpaged endpoint (pickers and exports need the whole list) and gets a sibling `<route>/page`. Paged endpoints exist for products (`api/products/page`, sorted by name, shop, category, price or createdOn), managed products (`api/products/managed/page`, filter `shopId`), management categories (`api/categories/management/page`), shop inventory (`api/shops/{shopId}/inventory/page`, filter `lowStockOnly`), product reviews (`api/products/{productId}/reviews/page`, with `reviews/summary` for the count and average), pending review reports (`api/reviews/reports/pending/page`), the customer's orders (`api/orders/page`), administrator order search (`api/orders/search/page`; both with sort keys, a status filter, `totalCount` and, for the customer, `from` and `to` dates), shop orders (`api/shops/{shopId}/orders/page`), order emails (`api/order-emails/page`), pending refunds (`api/refunds/pending/page`) and disputes (`api/disputes/pending/page`), shop returns (`api/shops/{shopId}/returns/page`), shop support cases (`api/shops/{shopId}/support/page`), shop member candidates (`.../memberships/candidates/page`) and the customer account and storefront lists notifications (`api/notifications/page`), addresses (`api/addresses/page`), wishlists (`api/wishlists/page`), saved products (`api/wishlists/{id}/items/page`), reward points history (`api/loyalty/ledger/page`) and approved shops (`api/shops/page`), and administrator users (`api/users/page`, the reference implementation). The other management lists are being moved one by one; see the [migration plan](MIGRATION_PLAN.md).
- Pickers that need the full option list use a dedicated options endpoint, not a page.

### How to add a paged list

Template: administrator users (`UsersController.GetPage`, `UserManagementService.GetPageAsync`, `UserRepository.GetManagedUserPageAsync`, `dbo.Auth_UserGetPage`, `pages/management/AdminPanel.jsx`). The common classes are `SortablePageRequest`, `SortSpec`/`ListSortKeys`, `PageArguments`, `PagedRecord`, `PagedStoredProcedure` and `PageResult<T>.Map`; a new list adds only its procedure, its page record, its mapping and, when it has filters, one request and one input class.

1. **Sort keys.** One `SortSpec` line per list in `FreshCart.Common/Contracts/ListSortKeys.cs` (the allowed keys, the default key, the default direction). Never one class per list. The stored procedure orders by the same keys and the web client's columns use them as `sortKey`.
2. **Request and DTO.** A list with no filters of its own takes `SortablePageRequest` straight in the controller and the service: add no request or input class. A list with filters adds ONE small `Requests/Get/<Feature>/Search<Feature>Request : SortablePageRequest` holding only the filters (DataAnnotations from `ValidationLimits`) and ONE `Dto/<Feature>/<Feature>PageInput : SortablePageRequest` holding the same filters, mapped in `ProfileMapper`. Lists that share a filter share the class (for example `SearchActiveRequest`).
3. **Controller.** `[HttpGet(ApiRoutes.<X>Page)]` (the constant is `"page"` under the feature's route, or the full `.../page` route), `[FromQuery]` request, map to the input DTO, call the service, map `PageResult<Dto>` to `PageResult<ResponseDTOs...>`, `Cache-Control: private, no-store` for private data, envelope; document `200`, `400`, `401`, `403`, `500`. Keep the old action unchanged. Authorization is the old action's.
4. **Service.** `var page = PageArguments.From(request, ListSortKeys.<Feature>);` (checks the paging bounds and trims the query, resolves the sort and direction; a sort without a direction is ascending, neither gives the default; a bad value is a `400`), the same scope and role checks as the unpaged method, one `InitialiseUnitOfWork()`, one repository call with `page` and the filters, and `return rows.Map(BuildDto);` (`PageResult<T>.Map` keeps `Page`, `PageSize`, `HasMore` and `TotalCount`).
5. **Repository.** One method `(IUnitOfWork unitOfWork, PageArguments page, <filters>)` that returns `PagedStoredProcedure.QueryAsync<<Entity>PageRecord>(unitOfWork, StoredProcedures.<X>, page, new { <filter parameters> })`. The helper adds `@Query`, `@Skip`, `@Take`, `@SortBy` and `@SortDescending` and reads `TotalCount` from the first row (0 when the page is empty). The page record inherits `PagedRecord` (the `TotalCount` column). Add the constant to `StoredProcedures.cs`.
6. **Procedure.** `dbo.<Entity>_GetPage` in `Stored Procedures` and `FreshCart.Database.sqlproj`, written as in [SQL coding standards](SQL_CODING_STANDARDS.md#paged-read-template); grants come from the schema-level `EXECUTE` in `Security/ApplicationRolePermissions.sql`.
7. **Mapping.** `Entity -> Dto` (service-owned members `Ignore()`d), `Request -> Input`, `PageResult<Dto> -> PageResult<Response>` (with `TotalCount`).
8. **UI.** Add `pagedPath="/api/<route>/page"` and `pagedFilters={{ ... }}` to the panel's `EntityManager` (drop `items`/`loading`), `sortKey` on the sortable columns; see [Frontend standards](FRONTEND_STANDARDS.md#loading-data). New text goes into `en`, `fr`, `hi` and `mr`.
9. **Verify.** Call the endpoint with valid and invalid `sort`, `direction`, `pageSize` and `page` (the invalid ones answer `400` envelopes), then search, sort, page and change the page size in the browser. Update the requirement, this list and the plans.

## Status codes and status messages

Every JSON response uses the `ApiResponse<T>` envelope:

```json
{ "status": 200, "success": true, "code": null, "message": "…", "data": { }, "traceId": "…", "path": "/api/categories" }
```

`code` is an `AppErrorCodes` value on failures. A `400` from model validation returns `ValidationApiResponse`, which adds `errors` (camelCase field name → messages). Health endpoints use their own bodies. Files travel inside the envelope as Base64 JSON (see [File responses and uploads](#file-responses-and-uploads)).

| Outcome | Status | Thrown or returned by | Error code |
| --- | --- | --- | --- |
| Read or change succeeded | `200 OK` | `CreateSuccessResponse` | none |
| Created | `201 Created` | `CreateSuccessResponse(data, StatusCodes.Status201Created)` | none |
| Request shape invalid | `400` | model binding (DataAnnotations) | `validation_error`, with `errors` |
| Business rule broken | `400` | `ValidationAppException` | the specific `AppErrorCodes` value |
| Not signed in, bad credentials or session | `401` | authentication / `UnauthorizedAppException` | `unauthorized`, `invalid_credentials` |
| Role or shop access not enough | `403` | `ForbiddenAppException` | `forbidden` |
| Missing or not visible to the caller | `404` | `NotFoundAppException` | `not_found` |
| Duplicate, stale or already-processed state | `409` | `ConflictAppException` | `conflict` or the specific code (`checkout_request_changed`, `checkout_in_progress`, `adjustment_already_open`) |
| Payment or gateway not available | `503` and related | `PaymentUnavailableAppException`, `ServiceUnavailableAppException` | `payment_unavailable`, `payment_not_configured`, `application_not_ready` |
| Rate limit | `429` | rate limiter | `PasswordPolicy.TooManyRequests` |
| Anything else | `500` | `CreateInternalErrorResponse` / `ApiExceptionMiddleware` | `internal_error` |

Messages are localized: `Accept-Language: fr` gives French; English is the default. See [Validation and errors](VALIDATION_AND_ERRORS.md).

## Endpoint groups

The route table is `FreshCart.Common/Constants/ApiRoutes.cs`; Swagger (Development, `/swagger`) lists the exact actions. Keep this table in step when a group is added.

| Group | Route prefix | Access |
| --- | --- | --- |
| Authentication | `api/auth` (register, login, refresh, forgot, reset and change password, verify email), `api/superusers` (bootstrap and create administrators) | public; change password and superusers authenticated or bootstrap key |
| Account | `api/account` (profile, picture, email verification, sessions), `api/addresses` | authenticated customer |
| Catalog | `api/products` (+ `/page`, `/managed`, variants, images, reviews, tax), `api/categories`, `api/shops` | public reads; shop and administrator writes |
| Shop setup | `api/shops/{shopId}/branches`, `.../branches/{branchId}/delivery-zones` and `delivery-slots`, `.../inventory`, `.../memberships`, `.../orders`, `.../returns`, `.../return-policy`, `.../loyalty`, `.../reports`, `.../support` | shop owner, active member or platform administrator, checked per shop |
| Shopping | `api/cart`, `api/wishlists`, `api/coupons`, `api/product-alerts`, `api/shopping-preferences`, `api/loyalty`, `api/delivery-zones`, `api/delivery-slots`, `api/payments/options` | public reads; authenticated customer |
| Orders | `api/orders` (checkout preview and checkout, Buy now under `direct/…`, payment, documents and invoices, reorder, disputes, returns, support, timeline, revision balance), `api/shipments/{shopOrderId}/substitutions` | customer owns the order; shop and administrator by scope |
| Payments | `api/payments` (Razorpay webhook), `api/orders/{orderId}/payment/…` | gateway signature checked; customer or administrator |
| Money back and moderation | `api/refunds`, `api/disputes`, `api/reviews/reports` | administrator |
| Platform operations | `api/users` (+ `/page`), `api/audit-logs` (+ `/page`), `api/order-emails`, `api/reports/platform`, `api/readiness` | administrator |
| Notifications | `api/notifications` | authenticated |
| Health | `health/live`, `health/ready` | public |

## Request models

- Live in `FreshCart.Common/Requests/Get|Post|Put|Delete/<Feature>/`, one class per file, named after the thing.
- Validated only with DataAnnotations; see [Validation and errors](VALIDATION_AND_ERRORS.md#dataannotations-on-request-models).
- Optional values are nullable; ids are `Guid`; money is `decimal` in the shop's currency unless a model documents otherwise.
- Classes with public get/set properties (no records, no `init`).
- No entity types inside a request. File uploads are JSON requests: `Requests.Post.Files.FileUploadRequest` (`fileName`, `contentType`, `contentBase64`) or a feature request that carries the same three fields plus its own (`ProductImageUploadRequest` adds `altText` and `sortOrder`). No `IFormFile` or `[FromForm]`.

## Response models

- Live in `FreshCart.Common/Responses/Get/<Feature>/`.
- Contain only what the caller needs: never password hashes, refresh token hashes, reset tickets or another customer's data. Shop-internal notes never reach customer responses.
- Keep the current JSON property names; the frontend and exports depend on them.

## File responses and uploads

Files (PDF, images, CSV and any other attachment) never travel as raw downloads or multipart uploads. Both directions use JSON, so every file response and every upload has the `ApiResponse<T>` envelope, the localized error messages and the validation `errors` map.

| Direction | Contract | Fields |
| --- | --- | --- |
| Response | `Responses.Get.Files.FileContentResponse` inside `ApiResponse<T>` | `fileName`, `contentType`, `size` (decoded bytes), `contentBase64` (standard alphabet, with padding) |
| Request | `Requests.Post.Files.FileUploadRequest` (or a feature request with the same fields) | `fileName`, `contentType`, `contentBase64` |
| Service | `DTOs.Files.FileContent` | `FileName`, `ContentType`, `byte[] Content` |

- A service returns `DTOs.Files.FileContent` (it names the file, for example the CSV exports and `profile-picture.png`); the controller maps it with `mapper.Map<DTOs.Files.FileContent, ResponseDTOs.Get.Files.FileContentResponse>`. Responses that carry private data set `Cache-Control: private, no-store`.
- The controller maps the upload request to the service DTO with AutoMapper. The Base64 decode happens in that map; the request class has already been validated (`[Required]`, `[MaxLength(ValidationLimits.FilesContentBase64MaximumLength)]` and `[Base64Content]`, which answers a `400 validation_error` with the field under `errors.contentBase64` for text that is not valid Base64). The service therefore only sees bytes and checks the business rules: the allowed media types, the decoded size limit and the file signature (magic bytes). A declared media type is never trusted without the signature check, and a client file name is never used as a storage name.
- Size limits: the decoded limit belongs to the feature (profile picture 2 MiB, support attachment 5 MiB, product image 5 MiB, `FileTransferPolicy.MaximumBytes`). Base64 adds about one third, so each upload action sets its own `[RequestSizeLimit]` (`ProfilePicturePolicy.MaximumRequestBytes`, `SupportPolicy.MaximumRequestBytes`, `FileTransferPolicy.MaximumRequestBytes`: the Base64 length plus `FileTransferPolicy.EnvelopeBytes` for the other JSON fields). Do not raise a global limit. A body over the action limit is refused by Kestrel with 413 before the action runs.
- A service that stores the file opens its unit of work after the file has been validated, not before. When it also writes a file outside the database (`ProductImageService.UploadAsync`), it deletes the stored file again if the database write fails.
- Catalog and product photos shown in lists and cards keep their `imageUrl` fields; only private or generated files (invoices, exports, profile pictures, support attachments) and uploads use this contract.
- Swagger: `[Consumes("application/json")]`, `ApiResponse<FileContentResponse>` on `200` downloads, and the `400`, `401`, `403`, `404` and `500` envelopes.
- The web client decodes with `utils/fileContent.js` (`saveFile`, `fileObjectUrl`, `fileToBlob`) and encodes a browser `File` with `fileToUpload`; see [Frontend standards](FRONTEND_STANDARDS.md#files).

## Constants

| Kind | Where | Example |
| --- | --- | --- |
| Stored procedure names | `FreshCart.Repository/StoredProcedures.cs` | `CatalogCategoryGetAll = "dbo.Category_GetAll"` |
| Error and message codes | `FreshCart.Common/Constants/AppErrorCodes.cs` | `validation_error`, `checkout_request_changed` |
| Field limits | `FreshCart.Common/Constants/ValidationLimits.cs`, `PagingPolicy.cs`, `PasswordPolicy.cs` | `PagingPolicy.MaximumSize` |
| Roles | `AppRoles.cs`, `ShopMembershipRoles.cs` | `PlatformAdmin`, `Manager` |
| Route prefixes | `ApiRoutes.cs` | `api/products` |
| Workflow states | `OrderStatuses.cs`, `PaymentStatuses.cs`, `PaymentMethods.cs`, `RefundStatuses.cs`, `ReturnStates.cs`, `DisputeStatuses.cs`, `ReviewReportStatuses.cs` | |
| Database connection | `DatabaseOptions.ConnectionName` | `ConnectionStrings:FreshCart` |

Constants are `public const` in a `public static class`. No magic strings or numbers in controllers, services, repositories or procedures.

## XML documentation

- Document interfaces and their members (`<summary>`, `<param>`, `<returns>`, `<exception>` for thrown `AppException` types).
- Document every controller action (Swagger reads it) including `<response code>` lines.
- Document every private helper: what it does and which business rule it implements.
- Say what happens and what is returned; do not repeat the method name.

## Logging

- Inject `ILogger<T>` into the class that logs (services and workers). Do not inject it into repositories.
- Use structured placeholders, never string interpolation.
- Never log passwords, access or refresh tokens, reset or verification links, SMTP or Razorpay credentials, connection strings, email addresses or whole request bodies.
- Controllers do not log; `ApiControllerBase.CreateInternalErrorResponse` logs unexpected failures with the trace id once.
