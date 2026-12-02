# FreshCart project review

Reviewed on December 2, 2026. The review compared the project guides with tracked source and exercised a basic development setup using a temporary SQL Server database.

## Findings and next steps

| Priority | Finding | Improvement |
| --- | --- | --- |
| 1 | Git tracks 1,080 files under `work/`, including compiled output and copies of `appsettings.Local.json`. It also tracks `frontend/.env.local`. Tracking these files makes local configuration easy to share by accident. | Inspect the tracked copies and history privately. Rotate any real credentials you find, then stop tracking generated builds and local-only settings. Keep a sanitized environment example for onboarding. [Local setup](GETTING_STARTED.md#2-configure-and-run-the-api) |
| 2 | Publishing to a new SQL Server database warned that two Identity unique indexes can reach 1,800 and 1,816 bytes, above the server’s 1,700-byte nonclustered index limit. Ordinary smoke-test registration passed. Inserts using large key values can fail. | Choose a key layout that fits the SQL limit and preserves uniqueness. Check existing data and test maximum-length values, duplicates, and the migration on a development copy before rolling out a schema change. [User logins](../src/DataLayer/FreshCart.Database/Tables/AspNetUserLogins.sql) · [User tokens](../src/DataLayer/FreshCart.Database/Tables/AspNetUserTokens.sql) |
| 3 | The repo has no tracked test project or GitHub Actions workflow. The frontend provides build and Storybook commands. | Add CI for API and frontend builds, then automate smoke tests using a fresh database. Start with sign-in and token refresh, access within and across shops, and checkout when stock or a delivery slot runs out. [Frontend scripts](../frontend/package.json) · [Shop access rules](ARCHITECTURE.md#7-shop-access-and-data-boundaries) |
| 4 | The API targets .NET 8, which reached end of support on November 10, 2026. API startup also has no application-level health endpoint or rate limiter. | Upgrade the application and verify dependency compatibility. Before public deployment, define health checks and request limiting at the API or gateway, and verify which controls the hosting environment already provides. [API target](../src/FreshCart.Api/FreshCart.Api.csproj) · [API startup](../src/FreshCart.Api/Program.cs) · [Microsoft support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) |
| 5 | The README pointed to old project paths and a missing guide. The architecture guide described an older catalog-only API. | Keep the corrected setup guide and feature references current when a route, configuration key, or workflow changes. [README](../README.md) · [API reference](API_DOCUMENTATION.md) · [Windows setup](GETTING_STARTED.md) |

## Verification results

| Check | Result |
| --- | --- |
| API build | Passed with `dotnet build src/FreshCart.Api/FreshCart.Api.csproj --no-restore -m:1`. Two `NU1900` warnings reported that NuGet vulnerability data was inaccessible in the build environment. |
| Frontend production build | Passed with Vite’s runner config loader and a temporary output directory. The default config loader tried to write to the frontend dependency directory, where this session had read access. |
| SSDT build and database publish | Built the SQL project with Visual Studio MSBuild and published the DACPAC to a newly created LocalDB database. The publish succeeded with the two index-size warnings above. |
| Startup and catalog | Swagger and the Vite homepage returned HTTP 200. The public catalog returned HTTP 200 with an empty list and the expected frontend CORS origin. |
| Authentication | A request for the profile without a token returned HTTP 401. Customer registration, sign-in, authorized profile access, and refresh token rotation passed against the local API. |

The smoke checks used HTTP requests and a temporary LocalDB database that was removed afterward. Interactive browser sign-in, inventory and checkout scenarios, Razorpay, refund settlement, and SMTP delivery were outside the checks performed.
