# FreshCart backend rules

Read [the repository rules](../AGENTS.md), [AI_RULES](../docs/AI_RULES.md), [architecture](../docs/ARCHITECTURE_RULES.md) and [alignment record](../docs/STANDARDS_ALIGNMENT.md). Existing implementation details in [coding standards](../docs/CODING_STANDARDS.md) describe the current source and its migration history.

Keep controller, service, repository and stored procedure responsibilities separate. Preserve existing scoped transactions and authorization until a coordinated migration is reviewed. Use the central ProfileMapper and StoredProcedure catalogs. Build the API and SQL project after relevant changes. Publishing to an existing database requires a reviewed deployment plan and a restored copy.
