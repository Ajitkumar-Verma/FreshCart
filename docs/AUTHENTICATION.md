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

## Forgot, reset, and change password

| Operation | Access | Request fields | Success |
| --- | --- | --- | --- |
| `POST /api/auth/forgot-password` | Anonymous | `email` | 200, generic `data.message` whether the active account exists or not |
| `POST /api/auth/reset-password` | Anonymous | `email`, `token`, `newPassword` | 200, sign in again |
| `POST /api/auth/change-password` | Authenticated | `currentPassword`, `newPassword` | 200, sign in again |

Passwords follow the existing 12–128 character policy. A new password must differ from the current password. Validation errors return 400 in the standard localized envelope. Missing authentication returns 401. Invalid, expired, used, and wrong-account reset tokens return the same 400 error. Password and token values belong in the JSON request body, never API query strings.

Reset links expire after 30 minutes. They are encrypted and authenticated with ASP.NET Core Data Protection, bound to the account identifier, normalized email, and credential version. A successful password reset or password change rotates the version, invalidating all outstanding reset links and access tokens, and revokes all refresh tokens for that account in the same SQL transaction. Other accounts remain signed in. Previously issued access tokens without the new credential-version claim may require sign-in again after deployment.

Forgot-password mail uses the existing `Smtp` settings. Configure `PasswordRecovery:ResetUrl` as the trusted absolute frontend reset-page URL, for example `https://shop.example.com/reset-password`, and `PasswordRecovery:Language` as `en` (default) or `fr`. The reset URL must have no query, fragment, or credentials; it comes from server configuration rather than caller input. Environment variables are `PasswordRecovery__ResetUrl` and `PasswordRecovery__Language`. Missing recovery URL or SMTP host/from-address returns a configuration error for all addresses. Mail is attempted immediately with a 30-second timeout. Transport errors are logged without the link and retain the generic success response; the customer can request another link. These security emails do not use the order email queue.

Each password endpoint permits five requests per remote IP per 15-minute window per application instance. Excess requests return a localized 429 envelope. Configure trusted proxy IP forwarding and shared limits at the gateway for a deployment with multiple API instances.

Data Protection uses the `FreshCart` application name and the host's default key storage. Persist and protect the key ring across restarts; API replicas must share keys and the application name. Ephemeral keys invalidate outstanding links on restart. The frontend reset page must read `email` and `token` from the emailed URL, submit them with the new password, avoid third-party resources that could receive the URL, and clear the token from browser history. Configure HTTPS in deployment. The frontend now provides Forgot password from sign-in, the reset page at `/reset-password`, and Change password in Profile. Successful password updates clear the current UI session and return to sign-in.

Publish the updated SSDT project before deploying the API: it adds `Auth_UserPasswordUpdate` and `Auth_RefreshTokenRevokeAll` and updates account queries to return `SecurityStamp`. No new table is required. Login and refresh serialize credential checks with token creation to coordinate with password changes.

After building the API and SQL project, run `./tests/Test-Passwords.ps1` from `src`. It uses a disposable LocalDB database and local SMTP receiver. It checks generic responses, usable email links, current-password verification, password validation, token tampering and account binding, replay prevention, session revocation, unrelated-account isolation, and request limits.
## Verified email and owned sessions

Profile exposes email verification and active sign-ins. Configure EmailVerification:VerifyUrl, SMTP and a protected durable DataProtection:KeyDirectory shared between replicas. Tickets expire after one hour, bind to account/email/credential versions and cannot be reused. Shopping remains available to unverified accounts.

Access tokens now carry session_id and require an active persisted family plus the existing security stamp. Owned session reads expose IDs/timestamps/isCurrent, never token hashes. Ending another session immediately invalidates its access and refresh tokens. Password recovery/change still revokes every session. Current-session local sign-out clears browser credentials. See [API additions](API_DOCUMENTATION.md#december-4-reliability-operations-and-support-apis).

## Shared SMTP and account emails

The selected Gmail server, port 587, STARTTLS, sender address and SMTP username are in src/FreshCart.Api/appsettings.json. The SMTP password remains outside the repository in Development User Secrets or the deployment secret Smtp__Password. Local verification/reset/order destinations are in appsettings.Development.json; production must supply its trusted HTTPS frontend destinations. The same scoped IEmailSender/SmtpEmailSender transport is used by every mail workflow.

| Event | Email behavior |
| --- | --- |
| Customer registration, platform-admin creation/bootstrap, managed-account creation | After commit, attempt a localized welcome email and a separate expiring verification link when configured. |
| Forgot password | Existing generic response; send a 30-minute account-bound reset link only for an existing account. |
| Successful reset/change password | After commit and session revocation, attempt a security confirmation containing neither the password nor reset tokens. |
| Manual email verification | Existing one-hour verification link with its existing error and rate-limit behavior. |
| Order/payment/status/cancellation/refund/tracking/return/support changes | Existing persisted order email queue and retry worker, using the shared SMTP configuration. |

Account welcome, automatic verification and password confirmations are immediate bounded attempts, not persistent queued mail. Their transport failures are logged by type and do not roll back a completed account/password operation. Verification can be resent from Profile. Failed or duplicate account creation and rejected password updates do not send these confirmations. Order email retry behavior is unchanged. See src/FreshCart.Api/README.Email.md for Windows setup and delivery checks.

## Editing account email

Administrators can edit an existing account email in Users; customers can edit their own email in Profile. A phone number is optional: null, blank or whitespace is accepted and stored as null, while a non-empty invalid phone number is rejected. The admin editor previously sent an empty string to the required-format Phone attribute and received 400 even for a valid email change; shared optional-phone validation and client normalization correct that mismatch. After an email change, sign in with the new email and request verification from Profile. Old verification links are invalidated and the new address starts unverified.
