# Database scripts

## Identity index limits

LoginProvider now uses NVARCHAR(128) in both Identity tables; ProviderKey and token Name retain NVARCHAR(450). The natural keys declare 1,156 and 1,172 bytes, below SQL Server 2016+'s 1,700-byte nonclustered key limit. Account GUIDs, external account keys, token names/values, audit fields and uniqueness are preserved. A provider name must fit 128 UTF-16 code units, independently of its external account key.

Back up the intended database, then apply the focused migration from src:

```powershell
Push-Location './DataLayer/FreshCart.Database/Scripts'
try {
    sqlcmd -S '<server>' -d '<database>' -E -I -b -i './Apply-IdentityIndexLimits.sql'
} finally {
    Pop-Location
}
```

Add -C only for a trusted local instance that requires trusting its certificate. The migration locks both tables until commit, audits actual byte lengths including trailing spaces, and aborts without truncation if any provider name is too long. Unexpected schemas or dependent-object failures roll back. The named unique constraints are recreated and the script can be rerun. Use a quiet deployment window and review provider integrations before deploying. Longer provider names need a separately designed migration, never substring conversion. Refresh readiness afterward: System_IndexReadiness checks deployed column widths. Future SSDT deployments use the same canonical widths.

## Existing deployment scripts

`Tables`, `Stored Procedures`, `Security`, and `UserDefinedTypes` are compiled into the SSDT database project. `PreDeployment.sql` removes the legacy tenant row-level security policy before SSDT drops tenant columns. `Script.PostDeployment.sql` runs the idempotent seed scripts and removes the old tenant registry objects after table constraints have been dropped. Use SSDT publish to deploy the database. Add repeatable data migrations here and include them from the appropriate deployment script. Do not put credentials in checked-in scripts.

For the one-time tenant-schema removal, publish with `Properties/PublishProfiles/FreshCart.TenantRemoval.publish.xml`. It disables SSDT's possible-data-loss blocker for this publish and keeps `DropObjectsNotInSource` disabled. The user rows remain; tenant IDs and tenant registry data are removed. Do not reuse this profile for routine releases; remove it after the tenant schema has been published.

## Focused profile-picture deployment

Publish the SQL project for a complete schema deployment. To apply only profile-picture support to an existing local database with Windows integrated authentication, run Apply-ProfilePictureSupport.ps1 with explicit -Server and -Database values; use -TrustServerCertificate only for a trusted local SQL instance that needs it. The helper reads the canonical procedure files, adds the two nullable picture columns when missing, and creates/alters the three profile procedures. Existing photo values are retained.

The helper passes sqlcmd -I and sets QUOTED_IDENTIFIER ON and ANSI_NULLS ON before creating/altering modules. Auth_UserPictureSet updates Users, whose filtered indexes require these settings. Creating the procedure under QUOTED_IDENTIFIER OFF causes SQL error 1934 on photo upload even when the file itself is valid. The helper checks the stored module metadata after deployment. Do not recreate this procedure through an ad hoc session with these options disabled.

Each IdentityIndexLimits script targets one table; the entry point retains the shared transaction so a failed audit or alteration rolls both changes back. Run the entry point rather than individual files. Tenant removal also uses one focused object script per include. These files are source/deployment preparation only; this refactor does not apply them to an existing database.

## Coordinated API and procedure release

This refactor changes write procedure contracts to completion/output flags and separate readers. Review and publish the SSDT deployment plan together with the matching API release in a maintenance window; an older API expecting returned rows is incompatible with these procedure definitions. This includes focused helpers that load canonical procedures, such as Apply-ProfilePictureSupport.ps1. Back up the intended database and verify its deployment plan before publication. Compilation and disposable-database checks do not migrate an existing installation.
