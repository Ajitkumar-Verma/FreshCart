-- Adds the application roles that are missing. Existing roles are left as they are.
-- Reference data every FreshCart database needs; safe to run on every deployment.
MERGE [dbo].[Roles] AS target
USING (VALUES
    (CONVERT(UNIQUEIDENTIFIER, '11111111-1111-4111-8111-111111111111'), N'Customer', N'CUSTOMER'),
    (CONVERT(UNIQUEIDENTIFIER, '22222222-2222-4222-8222-222222222222'), N'ShopOwner', N'SHOPOWNER'),
    (CONVERT(UNIQUEIDENTIFIER, '33333333-3333-4333-8333-333333333333'), N'ShopStaff', N'SHOPSTAFF'),
    (CONVERT(UNIQUEIDENTIFIER, '44444444-4444-4444-8444-444444444444'), N'PlatformAdmin', N'PLATFORMADMIN')
) AS source ([Id], [Name], [NormalizedName])
ON target.[NormalizedName] = source.[NormalizedName]
WHEN NOT MATCHED THEN INSERT ([Id], [Name], [NormalizedName]) VALUES (source.[Id], source.[Name], source.[NormalizedName]);
