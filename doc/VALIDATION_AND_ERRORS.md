# Validation and errors

Read with the [mandatory rules](AI_RULES.md). Two kinds of check, in two places:

| Check | Example | Where | How |
| --- | --- | --- | --- |
| Request shape | required, length, range, pattern, email, phone | Request class | DataAnnotations |
| Business rule | not your order, stock changed, slot full, coupon expired, refund exceeds payment, stale checkout request | Service | `Guard` or a typed exception with an `AppErrorCodes` value |

The service never repeats a shape check. Put required, length, range and format rules on the request class.

## DataAnnotations on request models

`[ApiController]` validates the request before the action runs. A failure answers `400` through `InvalidModelStateResponseFactory` in `Program.cs` as a `ValidationApiResponse`. The action and the service only ever see a valid request.

Messages come from the `ValidationMessages` resources (`ValidationMessages.resx` English, `ValidationMessages.fr.resx` French) through `ValidationKeys`; limits come from `ValidationLimits`, patterns from `ValidationPatterns`:

```csharp
public sealed class CreateCategoryRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    [MaxLength(ValidationLimits.CatalogCategoryNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [Range(ValidationLimits.CatalogCategorySortOrderMinimum, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int SortOrder { get; set; }
}
```

Rules:

- No numbers or regular expressions in attributes; use `ValidationLimits` and `ValidationPatterns` constants.
- Every attribute names its message resource; never inline English text.
- Passwords follow `AuthPolicy` (12 to 128 characters); a new password must differ from the current one (a service rule).
- Optional phone numbers use `[OptionalPhone]`.
- A request that does not come through a controller (the bootstrap administrator path) is checked with `Validator.TryValidateObject`, so the same attributes apply.
- Nested objects and lists carry their own attributes.
- Paged list requests use `PageRequest` and the paging limits in `PagingPolicy`.

## Field errors in the response

```json
{ "status": 400, "success": false, "code": "validation_error", "message": "…", "data": null,
  "traceId": "…", "path": "/api/categories",
  "errors": { "name": ["Name is required."] } }
```

- Keys are the property path with each segment camelCased (`ModelStateErrors.Create`): `NewPassword` becomes `newPassword`.
- A value that cannot be converted gets the generic localized message, never the parser's text.
- The web client shows each message under the field of the same `name` (see [Frontend standards](FRONTEND_STANDARDS.md#forms-and-field-messages)). Business-rule failures carry no field and show inside the submitted form, above its buttons (a toast when no form started the action).

## Guard

`FreshCart.Common/Validation/Guard.cs`. Every check takes an `AppErrorCodes` value (not text) or a parameter name:

| Method | Behaviour |
| --- | --- |
| `Guard.Found(value)` | Returns the value or throws `NotFoundAppException` |
| `Guard.ThrowIf<TException>(condition, errorCode)` | Throws `TException` (any `AppException` with an error-code constructor) when the condition is true |
| `Guard.ThrowIfNot<TException>(condition, errorCode)` | Throws `TException` when the condition is false |
| `Guard.ThrowIfNull<TException, TValue>(value, errorCode)` | Returns the non-null value or throws `TException` |
| `Guard.IsTrue(condition, errorCode)`, `Guard.IsFalse(condition, errorCode)` | Throws `ValidationAppException` when the condition does not hold |
| `Guard.NotNull(value, name)`, `Guard.NotNullOrWhiteSpace(value, name)` | Throws `ValidationAppException`; the second returns the trimmed text |
| `Guard.Positive(value, name)`, `Guard.NonNegative(value, name)`, `Guard.NotEmpty(guid, name)` | Number and `Guid` checks |
| `Guard.OptionalTrimmed(value)` | Trims optional text, null stays null |

Pick the exception the status needs: `Guard.ThrowIf<ConflictAppException>(exists, AppErrorCodes.CategoryAlreadyExists)`, `Guard.ThrowIfNot<NotFoundAppException>(deleted, AppErrorCodes.NotFound)`. `Guard` creates the exception with `Activator.CreateInstance(type, errorCode)`, so it works only for exceptions whose constructor takes just the code. `PaymentUnavailableAppException` has an extra optional constructor parameter and is therefore thrown directly (`throw new PaymentUnavailableAppException(...)`), not through `Guard`.

Exceptions (all derive from `AppException(statusCode, errorCode)` in `FreshCart.Common/Exceptions`; `ApiControllerBase.CreateErrorResponse` answers them):

| Exception | Status | Use for |
| --- | --- | --- |
| `ValidationAppException` | 400 | A business rule is broken |
| `UnauthorizedAppException` | 401 | Missing or invalid credentials or session |
| `ForbiddenAppException` | 403 | The caller's role or shop access does not allow the action |
| `NotFoundAppException` | 404 | The resource is missing or not visible to the caller |
| `ConflictAppException` | 409 | Duplicate, stale or already-processed state |
| `PaymentUnavailableAppException`, `ServiceUnavailableAppException`, `ConfigurationAppException` | 503 and related | The gateway or a required configuration is unavailable |

Never `throw new Exception("text")` in a service. Prefer `Guard` over an `if (...) { throw ...; }`, and never wrap a `Guard` call in an `if` that tests the same condition. Keep an explicit `throw new ...AppException(...)` only when building the exception needs data that exists once the check failed, or for `PaymentUnavailableAppException`.

## Localized messages

1. Add the code to `FreshCart.Common/Constants/AppErrorCodes.cs`: `public const string CouponExpired = "coupon_expired";`
2. Add English text to `Resources/Errors.en.json` and French text to `Resources/Errors.fr.json` under the same key.
3. Throw the exception with the code; `IErrorLocalizer.GetMessage(code, language)` picks the language from `Accept-Language` (`en` default, `fr`), falling back to English and then to the code itself.
4. Validation attribute text goes into `ValidationMessages.resx` and `ValidationMessages.fr.resx` with a `ValidationKeys` constant.

The English and French catalogs must hold the same keys. No English text in C# or SQL, except configuration error text for operators. Order document and notification text is localized the same way (`OrderDocumentMessages`, `OrderNotificationMessages`).

## Success messages

Every success envelope carries the localized `request_succeeded` message by default. A feature needing a specific message adds a code and both translations the same way.
