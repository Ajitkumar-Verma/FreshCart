# Database scripts

`Tables`, `Stored Procedures`, `Security`, and `UserDefinedTypes` are compiled into the SSDT database project. `PreDeployment.sql` removes the legacy tenant row-level security policy before SSDT drops the tenant columns. `Script.PostDeployment.sql` runs the idempotent seed scripts after the schema is published. Use SSDT publish to deploy the database. Add repeatable data migrations here and include them from the appropriate deployment script. Do not put credentials in checked-in scripts.
