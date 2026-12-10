-- Back up the intended database first. Run using sqlcmd -E -I -b.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Keep concurrent writes from bypassing the length audit.
    DECLARE @LoginRows BIGINT, @TokenRows BIGINT;
    SELECT @LoginRows = COUNT_BIG(*) FROM dbo.UserLogins WITH (TABLOCKX, HOLDLOCK);
    SELECT @TokenRows = COUNT_BIG(*) FROM dbo.UserTokens WITH (TABLOCKX, HOLDLOCK);

    IF COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') NOT IN (256, 900)
        OR COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') NOT IN (256, 900)
        OR COL_LENGTH(N'dbo.UserLogins', N'ProviderKey') <> 900
        OR COL_LENGTH(N'dbo.UserTokens', N'Name') <> 900
        THROW 51000, 'Unexpected Identity columns. Review the schema before migration.', 1;

    IF EXISTS (SELECT 1 FROM dbo.UserLogins WHERE DATALENGTH(LoginProvider) > 256)
        OR EXISTS (SELECT 1 FROM dbo.UserTokens WHERE DATALENGTH(LoginProvider) > 256)
        THROW 51001, 'A login provider exceeds 128 Unicode code units. No data was changed. Review provider names before migration.', 1;

    IF COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') = 900
    BEGIN
        ALTER TABLE dbo.UserLogins DROP CONSTRAINT UQ_UserLogins_Natural;
        ALTER TABLE dbo.UserLogins ALTER COLUMN LoginProvider NVARCHAR(128) NOT NULL;
        ALTER TABLE dbo.UserLogins ADD CONSTRAINT UQ_UserLogins_Natural UNIQUE NONCLUSTERED (LoginProvider, ProviderKey);
    END;

    IF COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') = 900
    BEGIN
        ALTER TABLE dbo.UserTokens DROP CONSTRAINT UQ_UserTokens_Natural;
        ALTER TABLE dbo.UserTokens ALTER COLUMN LoginProvider NVARCHAR(128) NOT NULL;
        ALTER TABLE dbo.UserTokens ADD CONSTRAINT UQ_UserTokens_Natural UNIQUE NONCLUSTERED (UserId, LoginProvider, Name);
    END;

    IF @LoginRows <> (SELECT COUNT_BIG(*) FROM dbo.UserLogins)
        OR @TokenRows <> (SELECT COUNT_BIG(*) FROM dbo.UserTokens)
        THROW 51002, 'Identity row counts changed during migration.', 1;

    IF COL_LENGTH(N'dbo.UserLogins', N'LoginProvider') + COL_LENGTH(N'dbo.UserLogins', N'ProviderKey') > 1700
        OR 16 + COL_LENGTH(N'dbo.UserTokens', N'LoginProvider') + COL_LENGTH(N'dbo.UserTokens', N'Name') > 1700
        THROW 51003, 'Identity indexes exceed the supported key width.', 1;

    COMMIT TRANSACTION;
    PRINT 'Identity index limits applied. Login keys: 1156 bytes; token keys: 1172 bytes. Account data and uniqueness retained.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
