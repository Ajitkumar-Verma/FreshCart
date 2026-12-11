-- Included by Apply-IdentityIndexLimits.sql inside its shared transaction.
IF @@TRANCOUNT = 0
    THROW 51000, 'Run the identity index orchestrator so both table changes are atomic.', 1;

DECLARE @LoginRows BIGINT;
DECLARE @LoginMaximumKeyBytes INT = 1700;
DECLARE @LoginAdditionalKeyBytes INT = 0;

SELECT @LoginRows = COUNT_BIG(*)
FROM dbo.UserLogins WITH (TABLOCKX, HOLDLOCK);

IF COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') NOT IN (256, 900)
    OR COL_LENGTH(N'dbo.UserLogins', N'ProviderKey') <> 900
    THROW 51000, 'Unexpected UserLogins columns. Review the schema before migration.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.UserLogins
    WHERE DATALENGTH(LoginProvider) > 256
)
    THROW 51001, 'A login provider exceeds 128 Unicode code units. No keys may be truncated.', 1;

IF COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') = 900
BEGIN
    ALTER TABLE dbo.UserLogins DROP CONSTRAINT UQ_UserLogins_Natural;
    ALTER TABLE dbo.UserLogins ALTER COLUMN LoginProvider NVARCHAR(128) NOT NULL;
    ALTER TABLE dbo.UserLogins ADD CONSTRAINT UQ_UserLogins_Natural UNIQUE NONCLUSTERED (LoginProvider, ProviderKey);
END;

IF @LoginRows <> (SELECT COUNT_BIG(*) FROM dbo.UserLogins)
    THROW 51002, 'UserLogins row counts changed during migration.', 1;

IF @LoginAdditionalKeyBytes + COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') + COL_LENGTH(N'dbo.UserLogins', N'ProviderKey') > @LoginMaximumKeyBytes
    THROW 51003, 'UserLogins indexes exceed the supported key width.', 1;
