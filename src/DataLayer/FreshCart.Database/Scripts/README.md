# Database scripts

`Tables`, `Stored Procedures`, `Security`, and `UserDefinedTypes` are compiled into the SSDT database project. `PreDeployment.sql` removes the legacy tenant row-level security policy before SSDT drops tenant columns. `Script.PostDeployment.sql` runs the idempotent seed scripts and removes the old tenant registry objects after table constraints have been dropped. Use SSDT publish to deploy the database. Add repeatable data migrations here and include them from the appropriate deployment script. Do not put credentials in checked-in scripts.

For the one-time tenant-schema removal, publish with `Properties/PublishProfiles/FreshCart.TenantRemoval.publish.xml`. It disables SSDT's possible-data-loss blocker for this publish and keeps `DropObjectsNotInSource` disabled. The user rows remain; tenant IDs and tenant registry data are removed. Do not reuse this profile for routine releases; remove it after the tenant schema has been published.
