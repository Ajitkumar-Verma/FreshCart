# FreshCart implementation rules

Read [docs/AI_RULES.md](docs/AI_RULES.md) before changing the API, database or frontend. It adapts the DineOps rules to FreshCart and takes precedence over older guidance where they differ. Read the relevant existing architecture documents and [the alignment record](docs/STANDARDS_ALIGNMENT.md) before migrating existing behavior.

Keep changes focused. Follow the target rules for new code and record legacy exceptions and migration work explicitly. Preserve authorization, financial history, transaction boundaries and API contracts. Never publish a database or run a data migration as part of a source build.

Use CRLF line endings. Build the affected projects and report checks that could not be run. Do not add test files unless requested.
