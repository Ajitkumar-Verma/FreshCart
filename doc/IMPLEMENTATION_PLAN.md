# Implementation Plan

Tracks the work still open against [Requirement details](REQUIREMENT_DETAILS.md). Update it in the same change as the work. Standards gaps in existing code are in the [migration plan](MIGRATION_PLAN.md); this plan covers delivery of the restructured application.

## Functional completion review

All backend functional requirements (FR01 to FR22) are implemented in source. FR23 (web client structure and design) is largely in place; the responsive pass and the remaining form and paging work are open. FR24 (database project, seeds, demo data) is implemented; the demo data still needs verification on a published disposable database. Payment, email and database behaviour need verification in each deployment, and the unit-of-work migration has been verified by build and static checks only.

## Phases

| Phase | Scope | Status |
| --- | --- | --- |
| 1 | Repository restructure to `FreshCart-API`, `FreshCart-UI`, `doc`, `tools`; replace old documentation with this set | Done |
| 2 | Fresh database project: reference seeds, single post-deployment script, permissions, removal of one-off scripts | Done |
| 3 | Dummy demo data (`Seed/DemoData.sql`) and `tools/Initialize-FreshCartDemo.ps1` for demo accounts through the API | Written; verify against a published disposable database |
| 4 | Web client structure: `api`, `components`, `config`, `context`, `forms`, `hooks`, `layouts`, `pages`, `styles`, `translations`, `utils` | Done |
| 5 | Design system: tokens (light and dark), cards, shadows, searchable `Select`, `DatePicker`, `DateTimePicker`, `FilterPanel`, toasts, notification centre, `Modal`, `ConfirmDialog`, `ValidatedForm` | Done; `styles/pages.css` still holds legacy rules ([migration plan](MIGRATION_PLAN.md) item 9) |
| 6 | Pages: one job per page; management as a sidebar layout with one screen per feature, add, edit and details in modals, deletes in `ConfirmDialog` | Done for management; address and wishlist add or edit still also have their own routes next to their modals |
| 7 | Responsive pass at 360, 768 and 1280 px in both themes; empty states and error page checked in a browser | Open |
| 8 | Server-paged management lists (migration plan item 4) | Open |
| 9 | Service-owned unit of work (`ServiceBase`, `IUnitOfWork`-first repositories), removal of cancellation tokens, DTO-returning services | Done in source; runtime verification open (migration plan item 3) |
| 10 | `TimeProvider`, sequential GUIDs and tools path repair (migration plan items 1, 2 and 14) | Open |

## Open work

- Run the API against a published disposable database and walk the main workflows (registration and sign-in, checkout with cash on delivery, a refund, a return, order documents); run `tools/Test-Passwords.ps1` and `tools/Test-OrderDocuments.ps1`.
- Verify the demo seed and script on a disposable database and record the demo accounts in the script header.
- Repair `tools/Start-Api.ps1`, `tools/Resolve-Dotnet.ps1` and `tools/Verify-Release.ps1` for the new folder layout, so CI runs them.
- Move the remaining `styles/pages.css` rules into `components.css`, and finish translating every string to `en.json` and `fr.json`.
- Run the pre-PR checklist on each phase.

## Workflow for new requirements

1. Add or update the requirement and acceptance criteria in [Requirement details](REQUIREMENT_DETAILS.md).
2. Read the standards for the layers you will touch ([guide](README.md)).
3. Implement the vertical slice: table and procedures, `StoredProcedures.cs`, repository (unit of work first), service (`ServiceBase`, returns DTOs), mapping, controller, localized messages, UI page and modal forms, translations.
4. Update the docs and this plan; build; run `tools/Test-CodingStandards.ps1` and the [pre-PR checklist](PRE_PR_CHECKLIST.md).
