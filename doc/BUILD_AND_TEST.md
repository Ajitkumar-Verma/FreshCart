# Build and test

How to set up, build, run and verify FreshCart on Windows. A source build never publishes a database or runs a data migration.

## Prerequisites

- .NET 8 SDK (the solution targets `net8.0`).
- Node.js with npm (CI uses Node 24; the frontend also builds with Node 22) and PowerShell 7.4 or newer for the scripts in `tools`.
- Visual Studio with the SQL Server Data Tools (SSDT) workload, and a SQL Server instance you control (LocalDB or SQL Server Express).

## Quick start: run locally on SQL Server

The shortest path from a clean checkout to a running application with demo data. Run every command from the repository root (`D:\Functions\FreshCart`): the paths are relative, and running from another folder gives "is not recognized as the name of a script file".

1. **Create the database.** Publish `FreshCart-API/Database/FreshCart.Database` to your server as described in [Create a fresh database](#create-a-fresh-database) (for example server `localhost`, database `FreshCart`). Check it with `EXEC dbo.System_SchemaReadiness;`.
2. **Save the two secrets once** (they live in your user profile, never in the repository; the API refuses to start without them):

   ```powershell
   $key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
   dotnet user-secrets set "Jwt:SigningKey" $key --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj
   dotnet user-secrets set "ConnectionStrings:FreshCart" "Server=localhost;Database=FreshCart;Integrated Security=True;TrustServerCertificate=True" --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj
   dotnet user-secrets list --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj
   ```

   - Use your own server name (`localhost\SQLEXPRESS` for an Express instance; `(localdb)\MSSQLLocalDB` for LocalDB). For a SQL login use `User Id=<user>;Password=<password>` instead of `Integrated Security=True`.
   - The signing key must be at least 32 bytes. In Visual Studio the same two values can be pasted into **Manage User Secrets** on the `FreshCart.Api` project as `Jwt:SigningKey` and `ConnectionStrings:FreshCart`.
3. **Start the API** (terminal 1). Use the `http` profile so it listens on port 5089, which the web client expects; the `IIS Express` profile uses another port:

   ```powershell
   dotnet run --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj --launch-profile http
   ```

   Check `http://localhost:5089/health/ready` (200) and open `http://localhost:5089/swagger`.
4. **Load the demo data** (terminal 2, with the API running). The script registers the four demo accounts through the API, then loads the demo shops, products, orders and GST settings. All four parameters are required and the password needs at least 12 characters; choose your own and never commit it. It is safe to run again:

   ```powershell
   .\tools\Initialize-FreshCartDemo.ps1 -ApiBaseUrl http://localhost:5089 -Server 'localhost' -Database FreshCart -Password '<at least 12 characters>'
   ```

   The SQL part uses Windows authentication through `sqlcmd` (install it if the script cannot find it). When it works it prints the four accounts and `FreshCart demo data loaded: 3 shops, 4 branches, 45 products with GST settings, 5 coupons, 7 orders`.
5. **Start the web client** (terminal 2 or 3) and sign in at `http://localhost:5173`:

   ```powershell
   npm --prefix FreshCart-UI install
   npm --prefix FreshCart-UI run dev
   ```

   | Role | Email |
   | --- | --- |
   | Customer | `demo.customer@freshcart.example` |
   | Shop owner | `demo.shopowner@freshcart.example` |
   | Shop staff | `demo.staff@freshcart.example` |
   | Platform administrator | `demo.admin@freshcart.example` |

   Every demo account uses the password you passed in step 4.

Stop the API and the client with `Ctrl+C`. Stop the API before building: a running copy locks its output files.

| Symptom | Cause and fix |
| --- | --- |
| `JWT signing key is missing or shorter than 32 UTF-8 bytes` | The secret is not saved for this project or is too short. Repeat step 2 and check with `dotnet user-secrets list`. |
| The connection string is empty or the API cannot open the database | Save `ConnectionStrings:FreshCart` (step 2); check the server name and that the database was published (step 1). |
| `The argument 'tools/...' is not recognized as the name of a script file` | The shell is not in the repository root. `cd D:\Functions\FreshCart` first, or give the full path: `pwsh -File D:\Functions\FreshCart\tools\Initialize-FreshCartDemo.ps1 ...`. |
| The script is blocked by the execution policy | Run `pwsh -File <script> ...`, or once per window `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass`. |
| The demo script cannot reach the API | Start the API first (step 3) and use the same port in `-ApiBaseUrl`. |
| The web client cannot reach the server | The API must listen on 5089 (`http` profile), or set `VITE_API_BASE_URL` in `FreshCart-UI/.env.local` and add the client origin to `Cors:AllowedOrigins`. |
| The build reports a locked file | A running API holds the output; stop it first. |
| `sqllocaldb` fails with error 575 from the PowerShell tool of a coding assistant | Start LocalDB from a different shell (`sqllocaldb start MSSQLLocalDB`). |

## Create a fresh database

A fresh database is built from `FreshCart-API/Database/FreshCart.Database` alone.

1. Open `FreshCart-API/FreshCart.sln` in Visual Studio, right-click `FreshCart.Database` and choose **Publish**, or publish with SqlPackage.
2. Target a new, empty database such as `FreshCartDev` on your local instance. Review the generated script first.
3. `PostDeployment.sql` runs after the schema and includes the reference seeds (`Seed/Roles.sql`, `Seed/Categories.sql`) and `Security/ApplicationRolePermissions.sql`. It creates no accounts and no demo rows; `Seed/DemoData.sql` is not part of it.
4. Confirm with the readiness procedure: `EXEC dbo.System_SchemaReadiness;`.

Never publish to a shared or production database from a development session; rehearse changes on a restored copy and keep a verified backup.

Database scripts that earlier versions kept under `Scripts` (tenant removal, identity index limits and similar one-off data fixes) are not part of the fresh database and are no longer in the project. Building the `.sqlproj` needs Visual Studio or SSDT MSBuild; `dotnet build` of the solution does not build it.

## Demo data

Dummy data for testing shops, products and orders is kept in `FreshCart-API/Database/FreshCart.Database/Seed/DemoData.sql` and loaded on request, never by a production publish. Publish the database and start the API first, then:

```powershell
pwsh tools/Initialize-FreshCartDemo.ps1 -ApiBaseUrl http://localhost:5089 -Server '(localdb)\MSSQLLocalDB' -Database FreshCartDev -Password '<at least 12 characters>'
```

All four parameters are required. The script registers the demo accounts through the running API (so the application hashes the passwords): a customer, a shop owner, shop staff and a platform administrator (`demo.customer@`, `demo.shopowner@`, `demo.staff@` and `demo.admin@freshcart.example`), then runs `Seed/DemoData.sql` with `sqlcmd`, which gives the owner, staff and administrator their roles and loads shops, branches, delivery zones and slots, products, GST settings (sample rates, HSN codes and a demo GSTIN per branch), stock, coupons, loyalty programs, addresses, wishlists and orders in every status. The script can be run again. Run it only against a development database. Its header documents the accounts and a SQL-only alternative.

## Configure

Local secrets never go in the repository. In `FreshCart-API/API/FreshCart.Api`:

```powershell
dotnet user-secrets set 'ConnectionStrings:FreshCart' 'Server=(localdb)\MSSQLLocalDB;Database=FreshCartDev;Integrated Security=True;TrustServerCertificate=True' --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj
dotnet user-secrets set 'Jwt:SigningKey' '<random value of at least 32 bytes, base64>' --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj
```

In Development the API also reads an ignored `appsettings.Local.json` for blank settings. In deployment use environment variables with double underscores (`ConnectionStrings__FreshCart`, `Jwt__SigningKey`).

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings:FreshCart` | SQL Server connection (required) |
| `Jwt:*` | Issuer, audience, signing key, token lifetimes |
| `Cors:AllowedOrigins` | Web client origins (default `http://localhost:5173`) |
| `Bootstrap:SuperUserKey` | One-time key for the first platform administrator; remove after setup |
| `Smtp:*` | Account and order emails; the password stays in secrets |
| `PasswordRecovery:ResetUrl`, `EmailVerification:VerifyUrl`, `OrderNotifications:FrontendUrl` | Trusted absolute client URLs used in emails |
| `DataProtection:KeyDirectory` | Durable key ring shared between replicas |
| `Razorpay:KeyId`, `KeySecret`, `WebhookSecret` | Online payments (optional for cash on delivery) |
| `ImageStorage:Directory`, `MaximumBytes` | Product image storage |

The web client reads `VITE_API_BASE_URL` (default `http://localhost:5089`); copy `FreshCart-UI/.env.example` to `.env.local` to change it.

## Build

```powershell
dotnet build FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj
npm --prefix FreshCart-UI ci
npm --prefix FreshCart-UI run build
```

The API project builds every referenced project (`FreshCart.Common`, `IRepository`, `Repository`, `IService`, `Service`). `dotnet build FreshCart-API/FreshCart.sln` also works but does not build the SQL project.

Build the database project with MSBuild from the Visual Studio installation (SSDT) to check the schema:

```powershell
& "<Visual Studio>\MSBuild\Current\Bin\MSBuild.exe" FreshCart-API/Database/FreshCart.Database/FreshCart.Database.sqlproj /t:Build /p:Configuration=Debug /nologo /verbosity:minimal
```

`node tools/Build-Frontend.mjs` runs the same Vite production build from the repository root.

## Run

```powershell
# Terminal 1: API (Development, Swagger at /swagger)
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj --urls http://localhost:5089

# Terminal 2: web client
npm --prefix FreshCart-UI run dev
```

`tools/Start-Api.ps1 -Port 5089` does the same through a standalone SDK build (its `-BuildOnly` build passes on the new layout).

Open `http://localhost:5173`. If you change the client origin, update `Cors:AllowedOrigins` and restart the API.

## Verify a change

1. Build the API project, the database project and the frontend.
2. Run the coding-standards check after building the API (it needs the built `FreshCart.Common.dll`):

   ```powershell
   pwsh -NoProfile -File tools/Test-CodingStandards.ps1 -CommonAssembly FreshCart-API/Model/FreshCart.Common/bin/Debug/net8.0/FreshCart.Common.dll
   ```

   It rejects records and `init` accessors, DTOs without setters, interface methods without a one-line summary, layer violations (controllers using repositories or entities, services using Dapper), any `CancellationToken` outside the four workers, `ReadinessController` and `RazorpayGateway`, `GetConnectionAsync`, `BeginAsync` or `CommandDefinition` in repositories, repository methods whose first parameter is not `IUnitOfWork unitOfWork`, `CommandType.Text`, `BaseService`, services with repositories that do not derive from `ServiceBase`, SQL manifest and procedure rules, EN and FR catalog key differences, and request validation and JSON round trips.
3. `node tools/Test-Frontend.mjs` runs the frontend logic checks (single refresh for parallel requests, authenticated PDF blobs, Base64 JSON file uploads and downloads, download errors, session-expiry events, formatting) and the static source checks (translation key and `{placeholder}` parity for every locale file (`en`, `fr`, `hi`, `mr`), `translate()` keys that exist, no `confirm()`, `alert()`, native `<select>` or native date inputs).
4. `pwsh tools/Verify-Release.ps1` is meant to run the API, SQL and frontend builds and the standards check; `-Integration` also publishes a disposable LocalDB database and runs the integration scripts (`Test-Passwords.ps1`, `Test-OrderDocuments.ps1`, which use `Start-TestSmtp.ps1`); `-AuditPackages` checks vulnerable packages. Its parts were run one by one on 2026-12-19: the SQL build, the publish to a disposable LocalDB database, `Test-Passwords.ps1` and `Test-OrderDocuments.ps1` pass; the single script, including `-AuditPackages`, has not been run end to end (migration plan, item 14). Parallel checkouts by 4, 8 and 16 customers on one shop and slot all succeeded on 2026-12-19 after the loyalty-lock ordering and the bounded deadlock retry in `CheckoutCoreAsync` (migration plan, item 3).
5. Check the workflow in a browser against a disposable database at phone, tablet and desktop widths, in light and dark themes: empty lists, modal forms with field messages, dropdown search, errors, horizontal overflow.
6. Report any check you could not run. Do not add test files unless requested.

## Smoke checks

1. `GET /api/products` anonymously returns 200 (an empty list is normal on a fresh database).
2. `GET /api/account/profile` without a token returns 401.
3. Register a customer (`POST /api/auth/register`), sign in, authorize Swagger with the access token and repeat the profile call (200).
4. In Swagger (Development only) type in the **Filter by tag** box to find an endpoint: it matches the controller name, HTTP method, path and summary, and every word typed must appear (for example `cancel`, `post checkout` or `orders/{orderId}`). The script is `FreshCart-API/API/FreshCart.Api/wwwroot/swagger/endpoint-filter.js`, injected in `Program.cs`; tags start collapsed and each request shows its duration.
4. For a cash-on-delivery checkout, create an approved shop with a branch, a product variant, stock, a delivery zone and slot, and a customer address in that zone (the demo data provides these), then add to cart and check out.
5. Razorpay and SMTP are optional; without SMTP the API logs and skips email.

## Publish

Publish the database first from a reviewed deployment plan, then the API, then the web client (`npm --prefix FreshCart-UI run build`; serve `dist` from a static host). API and database are deployed together: a new API needs the schema of the same commit. Provide secrets through the host's secret store, HTTPS and trusted proxy settings, and persist the Data Protection key ring.

## Continuous integration

`.github/workflows/verify.yml` runs `tools/Verify-Release.ps1 -Integration -AuditPackages` on Windows with LocalDB and SSDT, and audits production frontend dependencies. Its SQL build and integration scripts were verified one by one on the new layout on 2026-12-19; the full single-script run has not been (migration plan, item 14).

## Line endings

All text files are CRLF (`.gitattributes`: `* text=auto eol=crlf`). Run `git diff --check` before handing off.

## Checking the invoice PDF and page

The PDF is built by `OrderPdfRenderer` and its section builders (`OrderPdf*Builder`, `OrderPdfFormat`, `OrderPdfLogo`) with MigraDoc and the embedded Noto Sans Regular and Bold fonts (SIL OFL; the rupee sign is in the font). Check it against a running API on a disposable database: `GET /api/orders/{id}/invoice/pdf` answers JSON with `fileName`, `contentType`, `size` and `contentBase64`; decode it, confirm it starts with `%PDF` and open it. Review single-shop, multi-shop, discounted, cancelled and older orders without tax data (no tax columns, no GSTIN lines), and an order with more than 20 items so the table header repeats and the totals stay together. Check the invoice page at 390, 820 and 1440 px in light and dark, **Download PDF** saving a valid file, the error state with **Try again**, and the print preview.
