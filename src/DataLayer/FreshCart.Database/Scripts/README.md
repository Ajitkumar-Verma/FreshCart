# Database scripts

`Tables`, `Stored Procedures`, `Security`, and `UserDefinedTypes` are compiled into the SSDT database project. `PreDeployment.sql` removes the legacy tenant row-level security policy before SSDT drops tenant columns. `Script.PostDeployment.sql` runs the idempotent seed scripts and removes the old tenant registry objects after table constraints have been dropped. Use SSDT publish to deploy the database. Add repeatable data migrations here and include them from the appropriate deployment script. Do not put credentials in checked-in scripts.

For the one-time tenant-schema removal, publish with `Properties/PublishProfiles/FreshCart.TenantRemoval.publish.xml`. It disables SSDT's possible-data-loss blocker for this publish and keeps `DropObjectsNotInSource` disabled. The user rows remain; tenant IDs and tenant registry data are removed. Do not reuse this profile for routine releases; remove it after the tenant schema has been published.

## Focused profile-picture deployment

Publish the SQL project for a complete schema deployment. To apply only profile-picture support to an existing local database with Windows integrated authentication, run Apply-ProfilePictureSupport.ps1 with explicit -Server and -Database values; use -TrustServerCertificate only for a trusted local SQL instance that needs it. The helper reads the canonical procedure files, adds the two nullable picture columns when missing, and creates/alters the three profile procedures. Existing photo values are retained.

The helper passes sqlcmd -I and sets QUOTED_IDENTIFIER ON and ANSI_NULLS ON before creating/altering modules. Auth_UserPictureSet updates AspNetUsers, whose filtered indexes require these settings. Creating the procedure under QUOTED_IDENTIFIER OFF causes SQL error 1934 on photo upload even when the file itself is valid. The helper checks the stored module metadata after deployment. Do not recreate this procedure through an ad hoc session with these options disabled.