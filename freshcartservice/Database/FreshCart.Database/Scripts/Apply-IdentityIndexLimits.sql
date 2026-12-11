-- Back up the intended database first. Run from this Scripts directory using sqlcmd -E -I -b.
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

:r .\IdentityIndexLimits\UserLogins.sql
:r .\IdentityIndexLimits\UserTokens.sql

    COMMIT TRANSACTION;
    PRINT 'Identity index limits applied without truncating account keys or changing row counts.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
