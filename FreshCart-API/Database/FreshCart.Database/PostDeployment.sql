-- Runs after every publish. Reference data and permissions only, all idempotent; no accounts or demo rows.
-- Accounts are created through the public registration endpoint (or the platform-administrator bootstrap endpoint).
-- Dummy test data lives in Seed\DemoData.sql, is not part of this script, and is loaded by tools\Initialize-FreshCartDemo.ps1.
:r Seed\Roles.sql
:r Seed\Categories.sql
:r Security\ApplicationRolePermissions.sql
