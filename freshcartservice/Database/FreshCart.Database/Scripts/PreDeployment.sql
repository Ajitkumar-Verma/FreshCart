IF EXISTS
(
    SELECT 1
    FROM sys.security_policies
    WHERE name = N'TenantIsolationPolicy'
      AND schema_id = SCHEMA_ID(N'dbo')
)
BEGIN
    DROP SECURITY POLICY dbo.TenantIsolationPolicy;
END;
GO
