-- Run during the documented maintenance deployment, before publishing SSDT.
IF OBJECT_ID(N'dbo.AspNetUserLogins',N'U') IS NOT NULL
BEGIN
    IF OBJECT_ID(N'dbo.UserLogins',N'U') IS NOT NULL
        THROW 50001, 'Both old and new identity tables exist; resolve the collision before migration.', 1;

    EXEC sys.sp_rename N'dbo.AspNetUserLogins', N'UserLogins';
END;
