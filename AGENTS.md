# FreshCart repository instructions

Before writing or changing code, discover and read **every Markdown file under `doc/`**, including subdirectories. Also read the root README and any instructions in the area being changed. Use the current implementation to verify behavior described by the documents.

1. Locate or add the requirement and acceptance criteria in [Requirement Details](doc/REQUIREMENT_DETAILS.md). Update its business objective, functional requirement or business conditions there when scope or rules change.
2. Follow the [development guide](doc/README.md): the [mandatory rules](doc/AI_RULES.md), [architecture](doc/ARCHITECTURE.md), the detailed standards it links (API, service, unit of work, repository, SQL, validation, mapping, frontend) and the [pre-PR checklist](doc/PRE_PR_CHECKLIST.md). Record exceptions and open items in the [migration plan](doc/MIGRATION_PLAN.md).
3. Update the relevant standards, schema, page map and [build and test](doc/BUILD_AND_TEST.md) documentation with the implementation. Use the [implementation plan](doc/IMPLEMENTATION_PLAN.md) to track remaining work.
4. Keep changes focused. Preserve authorization, financial history, transaction boundaries and API contracts. Never publish a database or run a data migration as part of a source build.
5. Use CRLF line endings. Build the affected projects (`dotnet build FreshCart-API/API/FreshCart.Api/FreshCart.Api.csproj`, `npm --prefix FreshCart-UI run build`), run `tools/Test-CodingStandards.ps1` and the other relevant checks ([Build and test](doc/BUILD_AND_TEST.md)) and report verification that was blocked. Review the diff for unrelated formatting changes. Do not add test files unless requested.
