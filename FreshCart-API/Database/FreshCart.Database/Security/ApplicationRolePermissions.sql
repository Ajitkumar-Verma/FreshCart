-- Grants the application and read-only roles their schema permissions. Included by PostDeployment.sql; safe to run again.
GRANT SELECT, INSERT, UPDATE, EXECUTE ON SCHEMA::dbo TO [FreshCartApp];
GO

GRANT SELECT ON SCHEMA::dbo TO [FreshCartReadOnly];
GO
