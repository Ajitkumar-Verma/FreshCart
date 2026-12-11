# Identity table rename deployment

These seven SQL files are manually reviewed maintenance migrations. Each file targets one table and refuses an old/new name collision. They preserve table data and object identity using sp_rename.

1. Stop API/background workers and account writes; take and verify a database backup.
2. Review the database for existing Users/Roles or other target-name collisions.
3. Run Rename_Users.sql, Rename_Roles.sql, Rename_UserRoles.sql, Rename_UserClaims.sql, Rename_RoleClaims.sql, Rename_UserLogins.sql and Rename_UserTokens.sql.
4. Generate and review the SSDT deployment plan against that renamed database. Abort if it proposes dropping/recreating identity tables or losing account data. Constraint/index definitions may be renamed or rebuilt by SSDT; review those operations too.
5. Publish the approved schema/procedures and deploy the matching API together. Verify sign-in, registration, roles, password recovery, session revocation and existing foreign-key relationships on a development copy first.

No scripts have been executed by this change. Do not publish the renamed project directly against the old schema without this reviewed migration. Rollback must restore the approved prior schema/application or verified backup; do not improvise a live reverse rename while requests are running.
