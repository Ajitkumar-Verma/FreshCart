# Run FreshCart locally on Windows

Start with a local development database and test accounts. The basic catalog and sign-in checks use SQL Server, the API, and the React frontend. Razorpay and SMTP are optional for those checks.

## 1. Install the tools and publish the database

- Install .NET 8 SDK and ASP.NET Core 10 runtime; use a compatible IDE or the CLI.
- Install Node.js 24+ with npm and PowerShell 7.4+ for release checks.
- Install Visual Studio with SQL Server Data Tools (SSDT) and use a SQL Server instance you control, such as LocalDB or SQL Server Express.

In Visual Studio, open [FreshCart.sln](../FreshCart.sln), then right-click **FreshCart.Database** and choose **Publish**. Select your local SQL Server instance and a fresh database name such as `FreshCartDev`. Review the generated script before publishing. The [post-deployment script](../src/DataLayer/FreshCart.Database/Scripts/Script.PostDeployment.sql) seeds application roles and runs database setup scripts. The role seed does not create shoppers, shops, or products.

## 2. Configure and run the API

Run these commands in PowerShell from the repository root. The example connection string uses LocalDB with Windows authentication. If you published to another instance, substitute that instance and database name.

```powershell
dotnet user-secrets set 'ConnectionStrings:FreshCart' 'Server=(localdb)\MSSQLLocalDB;Database=FreshCartDev;Integrated Security=True;TrustServerCertificate=True' --project src/FreshCart.Api/FreshCart.Api.csproj
```

Generate the development JWT signing key using [Authentication and local secrets](AUTHENTICATION.md#local-secrets). Then build and run the API project.

```powershell
dotnet build src/FreshCart.Api/FreshCart.Api.csproj
dotnet run --project src/FreshCart.Api/FreshCart.Api.csproj --launch-profile http
```

The `http` launch profile sets the Development environment. Open `http://localhost:5089/swagger`. Build and publish the SQL project with SSDT when using the full solution.

## 3. Run the frontend

In a second terminal from the repository root:

```powershell
Set-Location frontend
npm ci
if (-not (Test-Path .env.local)) {
    Copy-Item .env.example .env.local
}
npm run dev
```

Open `http://localhost:5173`. The frontend uses `VITE_API_BASE_URL` and defaults to `http://localhost:5089`. If you change the frontend origin, update the API’s `Cors:AllowedOrigins` configuration and restart the API.

## 4. Run the smoke checks

1. In Swagger, call `GET /api/products` before signing in. Expect HTTP 200 and a list in `data`. An empty list is normal for a new database. Browse the catalog in the storefront and confirm it loads.
2. Call `GET /api/account/profile` without a token and expect HTTP 401.
3. Register a disposable customer through `POST /api/auth/register` with a test email, display name, and a password of at least 12 characters. Sign in with the same account through `POST /api/auth/login` and copy `data.accessToken`.
4. Select **Authorize** in Swagger and paste the access token. Repeat `GET /api/account/profile` and expect HTTP 200 with the signed-in customer’s profile. Sign in through the storefront to check the browser-to-API connection as well.
5. For a populated catalog or a cash-on-delivery checkout, follow the [administrator bootstrap instructions](AUTHENTICATION.md#first-platform-administrator), then prepare an approved shop with a branch, product variant, stock, delivery zone, and slot. Create a customer address covered by that zone and add the item to the cart.

### Optional integrations

- **Cash on delivery** uses the database and checkout setup above.
- **Razorpay checkout** also requires test credentials in `Razorpay:KeyId` and `Razorpay:KeySecret`. Follow the [checkout and payment flow](API_DOCUMENTATION.md#checkout-payments-and-refunds).
- **Order confirmation email** requires SMTP settings. Use a local mail catcher or test inbox. The API skips email sending when SMTP is unconfigured.

## December 4 update

Publish the updated SQL project before restarting the .NET 8 API. Configure a database connection explicitly: the machine-specific default was removed. See [implementation details](REQUIREMENTS_IMPLEMENTATION.md) for webhook signing, verification email, durable keys, policies, release checks and remaining index/repository work.

## Build with the current Visual Studio installation

The application targets .NET 8 and supports the installed Visual Studio 2022 version 17.13. Close and reopen the solution after this target change so Visual Studio reloads its project references. Build the solution normally. No .NET 10 SDK is required.

From the repository root, the optional standalone development command is `./src/scripts/Start-Api.ps1`. Add `-BuildOnly` to check the build, or `-Port 5090` to choose another port. It builds into an isolated output folder and does not stop any existing process.
