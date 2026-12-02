# Authentication and local secrets

FreshCart requires authentication by default. The public authentication endpoints issue or renew tokens, and the public catalog permits anonymous browsing. The API uses the ASP.NET Core Identity password hasher and validates the JWT signature, issuer, audience, and expiration.

| Operation | Request |
| --- | --- |
| Register a customer | `POST /api/auth/register` with `email`, `password`, `displayName`, and optional `phoneNumber` |
| Sign in | `POST /api/auth/login` with `email` and `password` |
| Renew a session | `POST /api/auth/refresh` with `refreshToken` |
| Read your profile | `GET /api/account/profile` with an access token |

Registration, login, and refresh return `data.accessToken`, `data.expiresAtUtc`, `data.refreshToken`, and `data.refreshTokenExpiresAtUtc`. Send the access token as `Authorization: Bearer <access-token>`. Swagger adds the `Bearer` prefix when you paste the token into **Authorize**.

Refresh tokens are opaque and stored as SHA-256 hashes. Each successful refresh revokes the submitted refresh token and returns a replacement pair. Replace both client-side tokens with the new values. If refresh returns HTTP 401, sign in again. For shop-scoped operations, the API also checks [ownership and membership](ARCHITECTURE.md#7-shop-access-and-data-boundaries).

## Local secrets

From the repository root in PowerShell, generate a random development signing key and store it in the API project’s User Secrets.

```powershell
$freshCartJwtBytes = [byte[]]::new(64)
$freshCartRng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$freshCartRng.GetBytes($freshCartJwtBytes)
$freshCartRng.Dispose()
$freshCartJwtKey = [Convert]::ToBase64String($freshCartJwtBytes)
dotnet user-secrets set 'Jwt:SigningKey' $freshCartJwtKey --project src/FreshCart.Api/FreshCart.Api.csproj
Remove-Variable freshCartJwtBytes, freshCartRng, freshCartJwtKey
```

During Development, the API can also read an ignored `src/FreshCart.Api/appsettings.Local.json` to fill settings whose values are blank. For deployment, provide credentials through environment variables or your host’s secret store. Environment variables use double underscores, for example `Jwt__SigningKey`.

## First platform administrator

Publish the database before bootstrapping so the administrator role exists. Set `Bootstrap:SuperUserKey` to a separate long random value in User Secrets. Call `POST /api/superusers/bootstrap` with that value in the `X-Bootstrap-Key` header and the `CreateSuperUserRequest` body shown in Swagger. Bootstrap is blocked once an active platform administrator exists. Remove the bootstrap secret after setup.

An authenticated platform administrator can add another administrator with `POST /api/superusers`. See the [API reference](API_DOCUMENTATION.md) for request and response details.
