-- Adds the default product categories that are missing (matched by Slug); existing rows, and any changes a platform
-- administrator made to them, are left as they are. Reference data every FreshCart database needs; safe to run on every deployment.
MERGE [dbo].[Categories] AS target
USING (VALUES
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000001'), N'Vegetables', N'vegetables', 1),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000002'), N'Fruits', N'fruits', 2),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000003'), N'Dairy', N'dairy', 3),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000004'), N'Bakery', N'bakery', 4),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000005'), N'Staples', N'staples', 5),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000006'), N'Spices', N'spices', 6),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000007'), N'Beverages', N'beverages', 7),
    (CONVERT(UNIQUEIDENTIFIER, 'c0000000-0000-4000-8000-000000000008'), N'Snacks', N'snacks', 8)
) AS source ([Id], [Name], [Slug], [SortOrder])
ON target.[Slug] = source.[Slug]
WHEN NOT MATCHED THEN INSERT ([Id], [Name], [Slug], [SortOrder]) VALUES (source.[Id], source.[Name], source.[Slug], source.[SortOrder]);
