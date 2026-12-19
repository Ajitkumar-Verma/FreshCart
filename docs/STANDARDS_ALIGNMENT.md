# Standards alignment

The target is [AI_RULES.md](AI_RULES.md), adapted from the DineOps documentation. FreshCart retains its existing public routes and database until a coordinated migration is verified.

## Current work

The storefront uses a responsive visual system, shared searchable selection, localized catalog text, resource hooks and a reusable validation form. Product creation uses the validation form. The product listing requests its page from the API and retains its rows while refreshing.

## Remaining migration

The existing codebase predates the target rules. In particular, service and repository signatures still use cancellation tokens and a shared scoped unit of work. Migrate ownership and signatures together across each call chain, preserving nested transaction behavior and authorization. Validate the API after each phase.

Legacy management lists still perform some searching and sorting locally. Migrate each list to an API-paged endpoint and shared table, adding supported server filters and sort fields before changing the UI. Migrate saving forms to ValidatedForm with request property names and localized field errors. Request validation now returns an errors dictionary keyed by camel-case field name. Product creation displays these messages beside its fields. Other forms still need migration to ValidatedForm.

Existing SQL and audit columns follow the FreshCart schema. Compare each table and procedure against the target conventions before changing keys, audit fields or soft-delete behavior. Use focused deployment scripts, a verified backup and a restored copy for rehearsal. No database is published by this change.

The full migration also requires updating remaining legacy text to the English and French catalogs, validating mapper configuration and checking desktop and mobile workflows. Compilation alone cannot establish database or behavioral conformance.
