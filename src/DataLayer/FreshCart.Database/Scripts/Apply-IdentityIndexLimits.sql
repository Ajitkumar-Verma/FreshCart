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
    SELECT @LoginRows = COUNT_BIG(*) FROM dbo.AspNetUserLogins WITH (TABLOCKX, HOLDLOCK);
    SELECT @TokenRows = COUNT_BIG(*) FROM dbo.AspNetUserTokens WITH (TABLOCKX, HOLDLOCK);

    IF COL_LENGTH(N'dbo.AspNetUserLogins', N'LoginProvider') NOT IN (256, 900)
        OR COL_LENGTH(N'dbo.AspNetUserTokens', N'LoginProvider') NOT IN (256, 900)
        OR COL_LENGTH(N'dbo.AspNetUserLogins', N'ProviderKey') <> 900
        OR COL_LENGTH(N'dbo.AspNetUserTokens', N'Name') <> 900
        THROW 51000, 'Unexpected Identity columns. Review the schema before migration.', 1;

    IF EXISTS (SELECT 1 FROM dbo.AspNetUserLogins WHERE DATALENGTH(LoginProvider) > 256)
        OR EXISTS (SELECT 1 FROM dbo.AspNetUserTokens WHERE DATALENGTH(LoginProvider) > 256)
        THROW 51001, 'A login provider exceeds 128 Unicode code units. No data was changed. Review provider names before migration.', 1;

    IF COL_LENGTH(N'dbo.AspNetUserLogins', N'LoginProvider') = 900
    BEGIN
        ALTER TABLE dbo.AspNetUserLogins DROP CONSTRAINT UQ_AspNetUserLogins_Natural;
        ALTER TABLE dbo.AspNetUserLogins ALTER COLUMN LoginProvider NVARCHAR(128) NOT NULL;
        ALTER TABLE dbo.AspNetUserLogins ADD CONSTRAINT UQ_AspNetUserLogins_Natural UNIQUE NONCLUSTERED (LoginProvider, ProviderKey);
    END;

    IF COL_LENGTH(N'dbo.AspNetUserTokens', N'LoginProvider') = 900
    BEGIN
        ALTER TABLE dbo.AspNetUserTokens DROP CONSTRAINT UQ_AspNetUserTokens_Natural;
        ALTER TABLE dbo.AspNetUserTokens ALTER COLUMN LoginProvider NVARCHAR(128) NOT NULL;
        ALTER TABLE dbo.AspNetUserTokens ADD CONSTRAINT UQ_AspNetUserTokens_Natural UNIQUE NONCLUSTERED (UserId, LoginProvider, Name);
    END;

    IF @LoginRows <> (SELECT COUNT_BIG(*) FROM dbo.AspNetUserLogins)
        OR @TokenRows <> (SELECT COUNT_BIG(*) FROM dbo.AspNetUserTokens)
        THROW 51002, 'Identity row counts changed during migration.', 1;

    IF COL_LENGTH(N'dbo.AspNetUserLogins', N'LoginProvider') + COL_LENGTH(N'dbo.AspNetUserLogins', N'ProviderKey') > 1700
        OR 16 + COL_LENGTH(N'dbo.AspNetUserTokens', N'LoginProvider') + COL_LENGTH(N'dbo.AspNetUserTokens', N'Name') > 1700
        THROW 51003, 'Identity indexes exceed the supported key width.', 1;

    COMMIT TRANSACTION;
    PRINT 'Identity index limits applied. Login keys: 1156 bytes; token keys: 1172 bytes. Account data and uniqueness retained.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
