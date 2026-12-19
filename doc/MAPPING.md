# Mapping

Read with the [mandatory rules](AI_RULES.md). FreshCart maps models with AutoMapper, as DineOps does. The controller owns the HTTP side, the service owns the entity side, and the DTO is what crosses between them.

## The flow

```text
Request (Get/Post/Put/Delete)  --controller-->  DTO  --service-->  Entity  --repository-->  stored procedure
stored procedure  -->  Entity  --service-->  DTO  (returned by the service)  --controller-->  ResponseDTOs.Get response  -->  envelope
```

| From | To | Mapped in |
| --- | --- | --- |
| `Requests.Get`, `Post`, `Put`, `Delete` `<Feature>.X` | `Dto.<Feature>.X` | Controller, with `mapper.Map<TRequest, TDto>(request)` |
| `Dto.<Feature>.X` | `Entities.<Feature>.X` | Service, when it builds an entity to write (`Mapper.Map<...>` or a private `Build...` helper that also sets the key and owned fields) |
| `Entities.<Feature>.X` | `Dto.<Feature>.X` | Service, before it returns (`Mapper.Map<DTOs...>`) |
| `Dto.<Feature>.X` | `Responses.Get.<Feature>.XResponse` | Controller |

Service interfaces (`FreshCart.IService`) accept and return `Dto` types, so **controllers never reference `FreshCart.Common.Entities`**. The standards script rejects it. Repository interfaces (`FreshCart.IRepository`) accept and return entities only.

Values the service owns are **not** taken from the request: the new `Id` (`unitOfWork.GeneratePrimaryKey()`), actor columns (`CreatedBy`, `UpdatedBy`), calculated totals, tax and discount amounts, statuses, snapshots and timestamps. A request is never mapped over stored state wholesale. Sensitive fields (password hashes, refresh token hashes, reset tickets, internal shop notes, `InternalId`) have no destination on a DTO or response.

## The profile

All maps live in one file, `BusinessLayer/FreshCart.Service/Mapping/ProfileMapper.cs` (about 320 maps), grouped by domain with a comment per group: Auditing, Auth, Catalog, Inventory, Marketplace, Notifications, Operations, Orders, Reports, Reviews, Shopping, Support, Tax, Validation. `MappingRegistration.cs` (`AddFreshCartMappings`) builds the configuration, calls `AssertConfigurationIsValid()` and `CompileMappings()`, and `Program.cs` asserts it again at start, so an unmapped member fails startup, not a user request. `IMapper` is scoped.

```csharp
CreateMap<Entities.Auditing.AuditLogEntry, DTOs.Auditing.AuditLogEntry>(MemberList.Destination)
    .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
    .ForMember(destination => destination.Action, options => options.MapFrom(source => source.Action));

CreateMap<DTOs.Auditing.AuditLogEntry, ResponseDTOs.Get.Auditing.AuditLogEntryResponse>(MemberList.Destination)
    .ForMember(destination => destination.Id, options => options.MapFrom(source => source.Id))
    .ForMember(destination => destination.Action, options => options.MapFrom(source => source.Action));
```

A controller action:

```csharp
var requestDto = mapper.Map<PostDTOs.Catalog.CreateCategoryRequest, DTOs.Catalog.CategoryInput>(request);
var serviceResult = await categories.CreateAsync(requestDto, GetActorId());
var response = mapper.Map<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(serviceResult);
```

A service method (`CategoryService`): `Mapper.Map<DTOs.Catalog.CategoryInput, Entities.Catalog.Category>(request)`, set `Id`, write, read the row back, `Mapper.Map<DTOs.Catalog.Category>(entity)`.

## Rules

- One profile, one file (`ProfileMapper`). Do not add per-feature profiles.
- Use `MemberList.Destination` and an explicit `ForMember` per destination member. Use `Ignore()` for service-owned or sensitive members, never a silent default.
- Alias model families only (`DTOs`, `Entities`, `PostDTOs`, `PutDTOs`, `GetDTOs`, `DeleteDTOs`, `ResponseDTOs`), never single types.
- Controllers inject `IMapper`; services use `Mapper` from `ServiceBase`.
- No hand-written property copying of request data in controllers.
- Keep logic out of maps: no repository calls, no business rules, no localization lookups.
- Response models keep the property names the frontend reads, so the JSON does not change.
- Add the map in the same change as the new model; the app must start.

## Deliberate exceptions

**Entity as an input of an internal service.** These interfaces still take an entity because the caller already holds the loaded row and the service is not an application boundary:

| Interface | Member |
| --- | --- |
| `IJwtTokenService` | `CreateToken(Entities.Auth.UserAccount user, ...)` |
| `IAccountEmailService` | `SendWelcomeAsync` and `SendPasswordChangedAsync` take `Entities.Auth.UserAccount` |
| `ITaxService` | `CalculateAsync` takes the delivery `Entities.Shopping.Address` |

**Entities built by hand.** A map cannot express calculation or per-field logic, so the service builds the entity itself (the key and owned fields are still set by the service):

| Where | What is built |
| --- | --- |
| `AuthService`, `UserManagementService` | `UserAccount` creation (normalised email, password hash, security stamp), refresh-token records |
| `OrderService` | substitution proposal, the checkout command entities (`OrderCreateCommand`, `ShopOrderCreateCommand`, `OrderItemCreateCommand`, `PaymentCreateCommand`, `CouponUsageCreateCommand`), refund records, checkout quote |
| `TaxService` | tax summaries and lines (`CheckoutTaxSummary`, `ShipmentTaxSummary`, `OrderTaxLine`) |
| `LoyaltyService` | ledger rows (append-only, computed points and balances) |
| `ProductService` | product and variant create |
| `ReadinessService`, `ReturnService`, `OrderDocumentService`, `SupportService`, `ReportService` | read models and documents assembled from several reads (readiness report and checks, return overview, order document, support case detail, operations report) |

Keep the number of such places small. A new write that is a plain copy of a DTO uses a map.

## Package

AutoMapper is referenced from `FreshCart.Service.csproj` (version 16.3.0). Check the package licence terms and advisories before changing the version; the licence decision is an open item in the [migration plan](MIGRATION_PLAN.md).

## Model classes

| Family | Folder | Notes |
| --- | --- | --- |
| Entity | `FreshCart.Common/Entities/<Feature>/` | Table columns and read results; no behaviour; never leaves the service and repository layers except in the exceptions above |
| DTO | `FreshCart.Common/Dto/<Feature>/` | Service input and output; no attributes |
| Request | `FreshCart.Common/Requests/Get`, `Post`, `Put`, `Delete` `/<Feature>/` | DataAnnotations only |
| Response | `FreshCart.Common/Responses/Get/<Feature>/` | API output, named `...Response`; never an entity |

Contract classes use public get/set properties; no records and no `init` accessors (`tools/Test-CodingStandards.ps1` checks this).
