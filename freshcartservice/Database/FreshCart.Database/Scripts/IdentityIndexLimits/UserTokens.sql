-- Included by Apply-IdentityIndexLimits.sql inside its shared transaction.
IF @@TRANCOUNT = 0
    THROW 51000, 'Run the identity index orchestrator so both table changes are atomic.', 1;

DECLARE @TokenRows BIGINT;
DECLARE @TokenMaximumKeyBytes INT = 1700;
DECLARE @TokenAdditionalKeyBytes INT = 16;

SELECT @TokenRows = COUNT_BIG(*)
FROM dbo.UserTokens WITH (TABLOCKX, HOLDLOCK);

IF COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') NOT IN (256, 900)
    OR COL_LENGTH(N'dbo.UserTokens', N'Name') <> 900
    THROW 51000, 'Unexpected UserTokens columns. Review the schema before migration.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.UserTokens
    WHERE DATALENGTH(LoginProvider) > 256
)
    THROW 51001, 'A login provider exceeds 128 Unicode code units. No keys may be truncated.', 1;

IF COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') = 900
BEGIN
    ALTER TABLE dbo.UserTokens DROP CONSTRAINT UQ_UserTokens_Natural;
    ALTER TABLE dbo.UserTokens ALTER COLUMN LoginProvider NVARCHAR(128) NOT NULL;
    ALTER TABLE dbo.UserTokens ADD CONSTRAINT UQ_UserTokens_Natural UNIQUE NONCLUSTERED (UserId, LoginProvider, Name);
END;

IF @TokenRows <> (SELECT COUNT_BIG(*) FROM dbo.UserTokens)
    THROW 51002, 'UserTokens row counts changed during migration.', 1;

IF @TokenAdditionalKeyBytes + COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') + COL_LENGTH(N'dbo.UserTokens', N'Name') > @TokenMaximumKeyBytes
    THROW 51003, 'UserTokens indexes exceed the supported key width.', 1;
