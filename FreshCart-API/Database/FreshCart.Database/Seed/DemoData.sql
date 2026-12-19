-- FreshCart demo (dummy test) data. NOT part of PostDeployment.sql: reference data only is deployed with the database.
--
-- Loads three shops with branches, delivery zones and slots, 45 products with variants, GST settings, stock (some low or out),
-- coupons, loyalty programs, addresses, wishlists, orders in every status with payments, history and reviews.
-- Catalog and order prices are in INR. Every row has a fixed GUID, so the script can be run any number of times.
--
-- It attaches the data to demo accounts it looks up by email, because password hashes come from ASP.NET Identity
-- and cannot be written here. Register them first (the PowerShell script below does):
--     demo.customer@freshcart.example   customer, owns the addresses, wishlists, orders, reviews
--     demo.shopowner@freshcart.example  owns the three shops (gets the ShopOwner role)
--     demo.staff@freshcart.example      works in two shops (gets the ShopStaff role)
-- When one of them does not exist this script prints a message and changes nothing.
--
-- Run it (the Categories and Roles reference rows from PostDeployment.sql must already exist):
--     .\tools\Initialize-FreshCartDemo.ps1 -ApiBaseUrl https://localhost:5001 -Server '(localdb)\MSSQLLocalDB' -Database FreshCart -Password '<12+ characters>'
-- or, with the accounts already registered, only this file:
--     sqlcmd -S "(localdb)\MSSQLLocalDB" -d FreshCart -E -b -I -i FreshCart-API\Database\FreshCart.Database\Seed\DemoData.sql
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Customer UNIQUEIDENTIFIER = (SELECT TOP (1) [Id] FROM [dbo].[Users] WHERE [NormalizedEmail] = N'DEMO.CUSTOMER@FRESHCART.EXAMPLE' AND [IsDeleted] = 0);
DECLARE @Owner UNIQUEIDENTIFIER = (SELECT TOP (1) [Id] FROM [dbo].[Users] WHERE [NormalizedEmail] = N'DEMO.SHOPOWNER@FRESHCART.EXAMPLE' AND [IsDeleted] = 0);
DECLARE @Staff UNIQUEIDENTIFIER = (SELECT TOP (1) [Id] FROM [dbo].[Users] WHERE [NormalizedEmail] = N'DEMO.STAFF@FRESHCART.EXAMPLE' AND [IsDeleted] = 0);

IF @Customer IS NULL OR @Owner IS NULL OR @Staff IS NULL
BEGIN
    PRINT N'FreshCart demo data skipped: register demo.customer@, demo.shopowner@ and demo.staff@freshcart.example first (tools\Initialize-FreshCartDemo.ps1 does this). Nothing was changed.';
    RETURN;
END;

IF (SELECT COUNT(*) FROM [dbo].[Categories] WHERE [IsDeleted] = 0 AND [Slug] IN (N'vegetables', N'fruits', N'dairy', N'bakery', N'staples', N'spices', N'beverages', N'snacks')) < 8
BEGIN
    PRINT N'FreshCart demo data skipped: the default categories are missing; publish the database (PostDeployment.sql) first. Nothing was changed.';
    RETURN;
END;

DECLARE @Now DATETIME2(7) = SYSUTCDATETIME();
DECLARE @Today DATE = CONVERT(DATE, @Now);

-- ---------------------------------------------------------------------------------------------------------------
-- Source rows. [No] is the row number and the last digits of the row's fixed GUID, so insert order must not change.
-- ---------------------------------------------------------------------------------------------------------------
CREATE TABLE #Shop
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '10000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [Name] NVARCHAR(160), [Slug] NVARCHAR(180), [Description] NVARCHAR(1000), [Fee] DECIMAL(5,2), [LoyaltyEnabled] BIT
);
INSERT #Shop ([Name], [Slug], [Description], [Fee], [LoyaltyEnabled]) VALUES
(N'Green Basket Organics', N'green-basket-organics', N'Farm-fresh vegetables and seasonal fruits sourced every morning from Nashik and Ratnagiri growers.', 5.00, 1),
(N'Daily Dairy & Bakery', N'daily-dairy-bakery', N'Fresh milk, curd, paneer and ghee with bread and pastries baked every morning in Bandra.', 7.50, 1),
(N'Spice Route Provisions', N'spice-route-provisions', N'Everyday staples, whole and ground spices, and tea blended and packed in Dadar.', 6.00, 0);

CREATE TABLE #Branch
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '11000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [ShopNo] INT, [Name] NVARCHAR(120), [AddressLine] NVARCHAR(250), [City] NVARCHAR(100), [PostalCode] NVARCHAR(20), [Latitude] DECIMAL(9,6), [Longitude] DECIMAL(9,6)
);
INSERT #Branch ([ShopNo], [Name], [AddressLine], [City], [PostalCode], [Latitude], [Longitude]) VALUES
(1, N'Andheri West', N'Shop 4, Lokhandwala Complex, Andheri West', N'Mumbai', N'400053', 19.136400, 72.829600),
(1, N'Powai', N'12 Hiranandani Gardens, Powai', N'Mumbai', N'400076', 19.117600, 72.906000),
(2, N'Bandra West', N'21 Hill Road, Bandra West', N'Mumbai', N'400050', 19.059600, 72.829500),
(3, N'Dadar East', N'8 Tilak Bridge Road, Dadar East', N'Mumbai', N'400014', 19.017800, 72.847800);

CREATE TABLE #Zone
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '12000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [BranchNo] INT, [Name] NVARCHAR(120), [PostalCode] NVARCHAR(20), [Fee] DECIMAL(10,2), [MinimumOrder] DECIMAL(10,2)
);
INSERT #Zone ([BranchNo], [Name], [PostalCode], [Fee], [MinimumOrder]) VALUES
(1, N'Andheri West', N'400053', 30, 199), (1, N'Juhu', N'400049', 40, 299), (1, N'Versova', N'400061', 35, 249),
(2, N'Powai', N'400076', 30, 199), (2, N'Chandivali', N'400072', 40, 299),
(3, N'Bandra West', N'400050', 25, 149), (3, N'Khar', N'400052', 30, 199), (3, N'Santacruz', N'400054', 40, 299), (3, N'Andheri West', N'400053', 45, 299),
(4, N'Dadar East', N'400014', 35, 199), (4, N'Matunga', N'400019', 40, 249), (4, N'Sion', N'400022', 45, 299), (4, N'Andheri West', N'400053', 60, 399);

CREATE TABLE #SlotTemplate ([Seq] INT, [StartsAt] TIME, [EndsAt] TIME, [Capacity] INT);
INSERT #SlotTemplate VALUES (1, '08:00', '10:00', 25), (2, '12:00', '14:00', 20), (3, '18:00', '20:00', 30);

CREATE TABLE #Product
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '20000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [Code] VARCHAR(20), [ShopNo] INT, [CategorySlug] NVARCHAR(120), [Name] NVARCHAR(180), [Description] NVARCHAR(2000), [Origin] NVARCHAR(120), [Season] NVARCHAR(80), [Grade] NVARCHAR(80), [Storage] NVARCHAR(500)
);
INSERT #Product ([Code], [ShopNo], [CategorySlug], [Name], [Description], [Origin], [Season], [Grade], [Storage]) VALUES
('TOMATO', 1, N'vegetables', N'Hybrid Tomato', N'Firm, juicy red tomatoes for curries, salads and chutneys.', N'Nashik, Maharashtra', N'Year-round', N'Grade A', N'Keep cool and dry; refrigerate once ripe.'),
('ONION', 1, N'vegetables', N'Red Onion', N'Pungent red onions with a long shelf life.', N'Nashik, Maharashtra', N'Year-round', N'Grade A', N'Store in a cool, ventilated place.'),
('POTATO', 1, N'vegetables', N'Potato', N'All-purpose potatoes, good for frying, boiling and mashing.', N'Agra, Uttar Pradesh', N'Winter', N'Grade A', N'Store away from light and onions.'),
('SPINACH', 1, N'vegetables', N'Spinach (Palak)', N'Tender spinach leaves, washed and trimmed.', N'Pune, Maharashtra', N'Winter', N'Grade A', N'Refrigerate and use within two days.'),
('CAULI', 1, N'vegetables', N'Cauliflower', N'Compact white cauliflower heads.', N'Nashik, Maharashtra', N'Winter', N'Grade A', N'Refrigerate in a loose bag.'),
('CARROT', 1, N'vegetables', N'Ooty Carrot', N'Sweet, crunchy orange carrots from the Nilgiris.', N'Ooty, Tamil Nadu', N'Winter', N'Grade A', N'Refrigerate in the crisper.'),
('BHINDI', 1, N'vegetables', N'Okra (Bhindi)', N'Slim, tender okra pods.', N'Thane, Maharashtra', N'Summer', N'Grade A', N'Refrigerate dry; use within three days.'),
('CAPSI', 1, N'vegetables', N'Green Capsicum', N'Crisp green bell peppers.', N'Pune, Maharashtra', N'Year-round', N'Grade A', N'Refrigerate in the crisper.'),
('CUCUM', 1, N'vegetables', N'Cucumber', N'Cool, crisp salad cucumbers.', N'Nashik, Maharashtra', N'Summer', N'Grade A', N'Refrigerate and use within four days.'),
('CORIA', 1, N'vegetables', N'Fresh Coriander', N'Fragrant coriander leaves with roots trimmed.', N'Pune, Maharashtra', N'Year-round', N'Grade A', N'Wrap in a damp cloth and refrigerate.'),
('BANANA', 1, N'fruits', N'Robusta Banana', N'Naturally ripened robusta bananas.', N'Jalgaon, Maharashtra', N'Year-round', N'Grade A', N'Keep at room temperature.'),
('APPLE', 1, N'fruits', N'Shimla Apple', N'Crisp, sweet apples from Himachal orchards.', N'Shimla, Himachal Pradesh', N'Autumn', N'Premium', N'Refrigerate for longer freshness.'),
('MANGO', 1, N'fruits', N'Alphonso Mango', N'Hand-picked Ratnagiri Alphonso mangoes, naturally ripened.', N'Ratnagiri, Maharashtra', N'Summer', N'Premium', N'Ripen at room temperature, then refrigerate.'),
('POMEG', 1, N'fruits', N'Bhagwa Pomegranate', N'Deep red, sweet pomegranates.', N'Solapur, Maharashtra', N'Winter', N'Grade A', N'Keep in a cool place.'),
('GRAPES', 1, N'fruits', N'Green Seedless Grapes', N'Sweet seedless green grapes.', N'Nashik, Maharashtra', N'Spring', N'Grade A', N'Refrigerate unwashed.'),
('PAPAYA', 1, N'fruits', N'Papaya', N'Ripe, soft and sweet papaya.', N'Pune, Maharashtra', N'Year-round', N'Grade A', N'Eat within two days of delivery.'),
('WMELON', 1, N'fruits', N'Watermelon', N'Juicy red watermelon, sold whole.', N'Solapur, Maharashtra', N'Summer', N'Grade A', N'Refrigerate once cut.'),
('ORANGE', 1, N'fruits', N'Nagpur Orange', N'Tangy-sweet Nagpur oranges.', N'Nagpur, Maharashtra', N'Winter', N'Grade A', N'Keep in a cool place.'),
('MILKF', 2, N'dairy', N'Full Cream Milk', N'Pasteurised full cream cow milk, 6% fat.', N'Aarey, Mumbai', N'Year-round', NULL, N'Keep refrigerated at 4 C or below.'),
('MILKT', 2, N'dairy', N'Toned Milk', N'Pasteurised toned milk, 3% fat.', N'Aarey, Mumbai', N'Year-round', NULL, N'Keep refrigerated at 4 C or below.'),
('CURD', 2, N'dairy', N'Fresh Curd (Dahi)', N'Thick, set curd made daily.', N'Bandra, Mumbai', N'Year-round', NULL, N'Keep refrigerated; use within five days.'),
('PANEER', 2, N'dairy', N'Fresh Paneer', N'Soft, fresh cottage cheese made from full cream milk.', N'Bandra, Mumbai', N'Year-round', NULL, N'Keep refrigerated; use within three days.'),
('BUTTER', 2, N'dairy', N'Salted Butter', N'Creamy salted table butter.', N'Anand, Gujarat', N'Year-round', NULL, N'Keep refrigerated.'),
('GHEE', 2, N'dairy', N'Cow Ghee', N'Slow-cooked golden cow ghee.', N'Anand, Gujarat', N'Year-round', NULL, N'Store in a cool, dry place.'),
('BREADW', 2, N'bakery', N'Whole Wheat Bread', N'Soft sandwich loaf made with whole wheat flour.', N'Bandra, Mumbai', N'Year-round', NULL, N'Store in a cool place; best within three days.'),
('BREADM', 2, N'bakery', N'Multigrain Bread', N'Loaf with oats, flax and sunflower seeds.', N'Bandra, Mumbai', N'Year-round', NULL, N'Store in a cool place; best within three days.'),
('PAV', 2, N'bakery', N'Ladi Pav', N'Soft Mumbai-style dinner rolls, baked fresh.', N'Bandra, Mumbai', N'Year-round', NULL, N'Best on the day of delivery.'),
('CROIS', 2, N'bakery', N'Butter Croissant', N'Flaky, buttery croissant.', N'Bandra, Mumbai', N'Year-round', NULL, N'Best on the day of delivery.'),
('MUFFIN', 2, N'bakery', N'Chocolate Muffin', N'Moist double chocolate muffin.', N'Bandra, Mumbai', N'Year-round', NULL, N'Store in a cool place; best within two days.'),
('CHAAS', 2, N'beverages', N'Masala Chaas', N'Spiced buttermilk with roasted cumin and mint.', N'Bandra, Mumbai', N'Summer', NULL, N'Keep refrigerated; shake before use.'),
('COCONUT', 2, N'beverages', N'Tender Coconut Water', N'Natural coconut water, no added sugar.', N'Kerala', N'Year-round', NULL, N'Keep refrigerated; drink on opening.'),
('COLDCOF', 2, N'beverages', N'Cold Coffee', N'Ready-to-drink cold coffee made with fresh milk.', N'Bandra, Mumbai', N'Year-round', NULL, N'Keep refrigerated.'),
('BASMATI', 3, N'staples', N'Basmati Rice', N'Aged long-grain basmati rice.', N'Karnal, Haryana', N'Year-round', N'Premium', N'Store in an airtight container.'),
('TOOR', 3, N'staples', N'Toor Dal', N'Unpolished split pigeon peas.', N'Gulbarga, Karnataka', N'Year-round', N'Grade A', N'Store in an airtight container.'),
('ATTA', 3, N'staples', N'Whole Wheat Atta', N'Stone-ground whole wheat flour.', N'Sehore, Madhya Pradesh', N'Year-round', N'Grade A', N'Store in an airtight container.'),
('MOONG', 3, N'staples', N'Moong Dal', N'Split yellow moong dal.', N'Indore, Madhya Pradesh', N'Year-round', N'Grade A', N'Store in an airtight container.'),
('TURMERIC', 3, N'spices', N'Turmeric Powder', N'High-curcumin turmeric powder from Sangli.', N'Sangli, Maharashtra', N'Year-round', N'Grade A', N'Keep airtight, away from light.'),
('CHILLI', 3, N'spices', N'Red Chilli Powder', N'Medium-hot Kashmiri-style chilli powder.', N'Guntur, Andhra Pradesh', N'Year-round', N'Grade A', N'Keep airtight, away from light.'),
('CUMIN', 3, N'spices', N'Cumin Seeds (Jeera)', N'Aromatic whole cumin seeds.', N'Unjha, Gujarat', N'Year-round', N'Grade A', N'Keep airtight, away from light.'),
('GARAMM', 3, N'spices', N'Garam Masala', N'House blend of roasted whole spices.', N'Mumbai', N'Year-round', N'Grade A', N'Keep airtight, away from light.'),
('PEPPER', 3, N'spices', N'Black Pepper', N'Bold Malabar black peppercorns.', N'Wayanad, Kerala', N'Year-round', N'Grade A', N'Keep airtight, away from light.'),
('BHUJIA', 3, N'snacks', N'Aloo Bhujia', N'Crunchy spiced potato and gram flour sev.', N'Bikaner, Rajasthan', N'Year-round', NULL, N'Reseal after opening.'),
('KHAKHRA', 3, N'snacks', N'Methi Khakhra', N'Thin roasted fenugreek wheat crisps.', N'Ahmedabad, Gujarat', N'Year-round', NULL, N'Reseal after opening.'),
('MAKHANA', 3, N'snacks', N'Roasted Makhana', N'Light, lightly salted roasted fox nuts.', N'Darbhanga, Bihar', N'Year-round', NULL, N'Reseal after opening.'),
('TEA', 3, N'beverages', N'Assam CTC Tea', N'Strong, aromatic Assam CTC tea for masala chai.', N'Dibrugarh, Assam', N'Year-round', N'Premium', N'Keep airtight, away from moisture.');

CREATE TABLE #Variant
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '21000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [Sku] AS CONVERT(NVARCHAR(80), N'FCD-' + RIGHT('0000' + CONVERT(VARCHAR(4), [No]), 4)),
    [ProductCode] VARCHAR(20), [UnitName] NVARCHAR(40), [UnitQuantity] DECIMAL(10,3), [UnitPrice] DECIMAL(10,2)
);
-- The first variant of each product is its default variant.
INSERT #Variant ([ProductCode], [UnitName], [UnitQuantity], [UnitPrice]) VALUES
('TOMATO', N'g', 500, 28), ('TOMATO', N'kg', 1, 52), ('TOMATO', N'kg', 2, 98),
('ONION', N'kg', 1, 38), ('ONION', N'kg', 2, 72), ('ONION', N'kg', 5, 175),
('POTATO', N'kg', 1, 32), ('POTATO', N'kg', 5, 150),
('SPINACH', N'bunch', 1, 25), ('SPINACH', N'g', 500, 40),
('CAULI', N'pcs', 1, 45),
('CARROT', N'g', 500, 40), ('CARROT', N'kg', 1, 75),
('BHINDI', N'g', 250, 30), ('BHINDI', N'g', 500, 55),
('CAPSI', N'g', 250, 35), ('CAPSI', N'kg', 1, 120),
('CUCUM', N'g', 500, 30), ('CUCUM', N'kg', 1, 55),
('CORIA', N'bunch', 1, 15), ('CORIA', N'g', 250, 40),
('BANANA', N'pcs', 6, 35), ('BANANA', N'pcs', 12, 65),
('APPLE', N'kg', 1, 180), ('APPLE', N'kg', 2, 345),
('MANGO', N'pcs', 6, 550), ('MANGO', N'pcs', 12, 1050),
('POMEG', N'kg', 1, 160), ('POMEG', N'g', 500, 85),
('GRAPES', N'g', 500, 70), ('GRAPES', N'kg', 1, 130),
('PAPAYA', N'kg', 1, 55),
('WMELON', N'pcs', 1, 90),
('ORANGE', N'kg', 1, 90), ('ORANGE', N'kg', 2, 170),
('MILKF', N'ml', 500, 34), ('MILKF', N'L', 1, 68),
('MILKT', N'ml', 500, 27), ('MILKT', N'L', 1, 54),
('CURD', N'g', 400, 40), ('CURD', N'kg', 1, 92),
('PANEER', N'g', 200, 85), ('PANEER', N'g', 500, 205),
('BUTTER', N'g', 100, 58), ('BUTTER', N'g', 500, 270),
('GHEE', N'ml', 500, 330), ('GHEE', N'L', 1, 640),
('BREADW', N'g', 400, 45),
('BREADM', N'g', 400, 60),
('PAV', N'pcs', 6, 30), ('PAV', N'pcs', 12, 55),
('CROIS', N'pcs', 1, 55), ('CROIS', N'pcs', 4, 200),
('MUFFIN', N'pcs', 1, 45), ('MUFFIN', N'pcs', 4, 170),
('CHAAS', N'ml', 200, 15), ('CHAAS', N'L', 1, 65),
('COCONUT', N'pcs', 1, 55),
('COLDCOF', N'ml', 250, 70),
('BASMATI', N'kg', 1, 135), ('BASMATI', N'kg', 5, 640), ('BASMATI', N'kg', 10, 1220),
('TOOR', N'kg', 1, 165), ('TOOR', N'kg', 5, 800),
('ATTA', N'kg', 5, 265), ('ATTA', N'kg', 10, 510),
('MOONG', N'g', 500, 80), ('MOONG', N'kg', 1, 155),
('TURMERIC', N'g', 100, 40), ('TURMERIC', N'g', 200, 75),
('CHILLI', N'g', 100, 45), ('CHILLI', N'g', 200, 85),
('CUMIN', N'g', 100, 55), ('CUMIN', N'g', 250, 130),
('GARAMM', N'g', 50, 48), ('GARAMM', N'g', 100, 90),
('PEPPER', N'g', 50, 70), ('PEPPER', N'g', 100, 135),
('BHUJIA', N'g', 200, 60), ('BHUJIA', N'g', 400, 115),
('KHAKHRA', N'g', 200, 70),
('MAKHANA', N'g', 100, 120),
('TEA', N'g', 250, 115), ('TEA', N'g', 500, 220);

CREATE TABLE #Coupon
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '30000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [ShopNo] INT NULL, [Code] NVARCHAR(40), [DiscountType] TINYINT, [DiscountValue] DECIMAL(10,2), [MinimumOrder] DECIMAL(10,2),
    [StartDays] INT, [EndDays] INT, [UsageLimit] INT NULL
);
-- DiscountType 0 = percentage, 1 = fixed amount. DIWALI25 has ended; FIRST100 allows one use and is used up by order 2.
INSERT #Coupon ([ShopNo], [Code], [DiscountType], [DiscountValue], [MinimumOrder], [StartDays], [EndDays], [UsageLimit]) VALUES
(NULL, N'WELCOME10', 0, 10, 199, -60, 300, NULL),
(NULL, N'FLAT50', 1, 50, 499, -30, 150, 500),
(2, N'DAIRY15', 0, 15, 299, -10, 60, 200),
(NULL, N'DIWALI25', 0, 25, 599, -100, -40, 1000),
(NULL, N'FIRST100', 1, 100, 399, -45, 120, 1);

CREATE TABLE #Address
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '40000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [Label] NVARCHAR(60), [RecipientName] NVARCHAR(160), [Phone] NVARCHAR(30), [AddressLine] NVARCHAR(300), [City] NVARCHAR(100), [PostalCode] NVARCHAR(20), [StateCode] NVARCHAR(2), [Instructions] NVARCHAR(500), [IsDefault] BIT
);
INSERT #Address ([Label], [RecipientName], [Phone], [AddressLine], [City], [PostalCode], [StateCode], [Instructions], [IsDefault]) VALUES
(N'Home', N'Demo Customer', N'9000000101', N'Flat 302, Sai Kripa Apartments, Lokhandwala Complex, Andheri West', N'Mumbai', N'400053', N'27', N'Call from the gate; no doorbell after 9 pm.', 1),
(N'Office', N'Demo Customer', N'9000000101', N'5th Floor, Tech Park One, Hiranandani Gardens, Powai', N'Mumbai', N'400076', N'27', N'Leave with the reception desk.', 0);

-- Orders. PayMethod 0 = cash on delivery, 1 = Razorpay; PayStatus 0 pending, 1 paid, 2 cancelled.
CREATE TABLE #Order
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, RIGHT('00000000' + CONVERT(VARCHAR(8), [No]), 8) + '-0060-4000-8000-000000000000'), -- the order number is built from the first 20 hex digits, so the row number leads
    [PayMethod] TINYINT, [PayStatus] TINYINT, [CouponCode] NVARCHAR(40) NULL, [DaysAgo] INT, [AddressNo] INT
);
INSERT #Order ([PayMethod], [PayStatus], [CouponCode], [DaysAgo], [AddressNo]) VALUES
(1, 1, N'WELCOME10', 21, 1),
(0, 1, N'FIRST100', 14, 1),
(0, 0, NULL, 0, 1),
(1, 1, N'FLAT50', 0, 1),
(0, 0, NULL, 0, 1),
(1, 2, NULL, 6, 2),
(1, 1, NULL, 9, 1);

-- ShopOrder status uses the order status numbers: 0 new, 1 confirmed, 2 preparing, 3 ready, 4 out for delivery, 5 delivered, 6 cancelled.
CREATE TABLE #ShopOrder
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '61000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [OrderNo] INT, [ShopNo] INT, [BranchNo] INT, [SlotSeq] INT, [Status] TINYINT, [DeliveryFee] DECIMAL(10,2), [Instructions] NVARCHAR(500) NULL
);
INSERT #ShopOrder ([OrderNo], [ShopNo], [BranchNo], [SlotSeq], [Status], [DeliveryFee], [Instructions]) VALUES
(1, 1, 1, 2, 5, 30, NULL),
(2, 2, 3, 1, 5, 45, N'Please keep the milk and curd cold.'),
(3, 1, 1, 3, 4, 30, NULL),
(4, 2, 3, 2, 2, 45, NULL),
(4, 3, 4, 1, 1, 60, NULL),
(5, 3, 4, 3, 0, 60, N'Pack the spices separately.'),
(6, 1, 2, 1, 6, 30, NULL),
(7, 3, 4, 2, 5, 60, NULL);

CREATE TABLE #OrderLine
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '62000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [OrderNo] INT, [ProductCode] VARCHAR(20), [Quantity] DECIMAL(10,3)
);
INSERT #OrderLine ([OrderNo], [ProductCode], [Quantity]) VALUES
(1, 'TOMATO', 2), (1, 'ONION', 2), (1, 'SPINACH', 3), (1, 'MANGO', 1), (1, 'BANANA', 2),
(2, 'MILKT', 4), (2, 'CURD', 2), (2, 'PANEER', 1), (2, 'BREADW', 2), (2, 'CROIS', 2),
(3, 'CARROT', 2), (3, 'BHINDI', 2), (3, 'CAPSI', 2), (3, 'CUCUM', 2), (3, 'APPLE', 1),
(4, 'GHEE', 1), (4, 'COLDCOF', 2), (4, 'BASMATI', 1), (4, 'TOOR', 1),
(5, 'TURMERIC', 1), (5, 'CHILLI', 1), (5, 'CUMIN', 1), (5, 'GARAMM', 1), (5, 'MAKHANA', 2),
(6, 'POTATO', 3), (6, 'GRAPES', 2), (6, 'PAPAYA', 1),
(7, 'ATTA', 1), (7, 'MOONG', 2), (7, 'BHUJIA', 2), (7, 'TEA', 1);

CREATE TABLE #Review
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '70000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [OrderNo] INT, [ProductCode] VARCHAR(20), [Rating] TINYINT, [Comment] NVARCHAR(1000)
);
INSERT #Review ([OrderNo], [ProductCode], [Rating], [Comment]) VALUES
(1, 'TOMATO', 5, N'Fresh and firm, and the delivery was on time.'),
(1, 'MANGO', 5, N'The sweetest Alphonso this season. Will order again.'),
(1, 'BANANA', 4, N'Good quality; a couple were a little ripe.'),
(2, 'PANEER', 5, N'Soft and fresh, made great paneer butter masala.'),
(2, 'BREADW', 4, N'Soft bread, good for sandwiches.'),
(2, 'CROIS', 3, N'Tasty but it arrived slightly cold.'),
(7, 'ATTA', 5, N'Rotis come out soft; the flour is fresh.'),
(7, 'BHUJIA', 4, N'Crunchy and well spiced.'),
(7, 'TEA', 5, N'Strong, aromatic tea; perfect for masala chai.');

CREATE TABLE #Wishlist
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '50000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [Name] NVARCHAR(100), [ReminderDays] INT NULL, [RepeatDays] INT NULL
);
INSERT #Wishlist ([Name], [ReminderDays], [RepeatDays]) VALUES (N'Favorites', NULL, NULL), (N'Weekly Essentials', 3, 7);

CREATE TABLE #WishItem
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '51000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [WishlistNo] INT, [ProductCode] VARCHAR(20), [Quantity] DECIMAL(10,3)
);
INSERT #WishItem ([WishlistNo], [ProductCode], [Quantity]) VALUES
(1, 'MANGO', 1), (1, 'PANEER', 1), (1, 'BASMATI', 1), (1, 'MAKHANA', 2),
(2, 'MILKT', 4), (2, 'BREADW', 2), (2, 'TOMATO', 2), (2, 'ONION', 2);

CREATE TABLE #Note
(
    [No] INT IDENTITY(1,1) NOT NULL,
    [Id] AS CONVERT(UNIQUEIDENTIFIER, '71000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), [No]), 12)),
    [Recipient] CHAR(1), [ProductCode] VARCHAR(20) NULL, [Title] NVARCHAR(160), [Message] NVARCHAR(1000), [IsRead] BIT
);
INSERT #Note ([Recipient], [ProductCode], [Title], [Message], [IsRead]) VALUES
('C', NULL, N'Order out for delivery', N'Your Green Basket Organics order is on its way. Keep your phone handy.', 0),
('C', NULL, N'Order delivered', N'Your order from Daily Dairy & Bakery was delivered. Tell us how it was.', 1),
('C', 'MANGO', N'Alphonso Mango is back in stock', N'Alphonso Mango, one of your favorites, is available again.', 0),
('O', NULL, N'New order received', N'A new order is waiting for confirmation at Spice Route Provisions.', 0),
('O', NULL, N'Stock is running low', N'Some products are at or below their reorder level. Review the inventory page.', 0);

-- Opening stock per branch and variant. Every seventh variant is low (below its reorder level of 10), every 31st is out of stock.
CREATE TABLE #Stock ([BranchNo] INT, [VariantNo] INT, [OnHand] DECIMAL(12,3), [Sold] DECIMAL(12,3));
INSERT #Stock ([BranchNo], [VariantNo], [OnHand], [Sold])
SELECT b.[No], v.[No],
       CASE WHEN v.[No] % 31 = 0 THEN 0 WHEN v.[No] % 7 = 0 THEN 4 ELSE 40 + (v.[No] * 13 + b.[No] * 5) % 80 END,
       ISNULL((SELECT SUM(l.[Quantity])
               FROM #OrderLine l
                    INNER JOIN #Product lp ON lp.[Code] = l.[ProductCode]
                    INNER JOIN #ShopOrder so ON so.[OrderNo] = l.[OrderNo] AND so.[ShopNo] = lp.[ShopNo]
                    INNER JOIN #Variant dv ON dv.[ProductCode] = l.[ProductCode]
                                          AND dv.[No] = (SELECT MIN(x.[No]) FROM #Variant x WHERE x.[ProductCode] = l.[ProductCode])
               WHERE so.[BranchNo] = b.[No] AND dv.[No] = v.[No] AND so.[Status] <> 6), 0)
FROM #Variant v
     INNER JOIN #Product p ON p.[Code] = v.[ProductCode]
     INNER JOIN #Branch b ON b.[ShopNo] = p.[ShopNo];

-- Default variant and priced lines.
CREATE TABLE #Line
(
    [No] INT, [OrderNo] INT, [ShopNo] INT, [ProductNo] INT, [VariantNo] INT, [Quantity] DECIMAL(10,3), [UnitPrice] DECIMAL(10,2), [LineTotal] DECIMAL(12,2)
);
INSERT #Line
SELECT l.[No], l.[OrderNo], p.[ShopNo], p.[No], v.[No], l.[Quantity], v.[UnitPrice], ROUND(l.[Quantity] * v.[UnitPrice], 2)
FROM #OrderLine l
     INNER JOIN #Product p ON p.[Code] = l.[ProductCode]
     INNER JOIN #Variant v ON v.[No] = (SELECT MIN(x.[No]) FROM #Variant x WHERE x.[ProductCode] = l.[ProductCode]);

CREATE TABLE #OrderTotal
(
    [OrderNo] INT, [OrderStatus] TINYINT, [Subtotal] DECIMAL(12,2), [DeliveryFee] DECIMAL(12,2), [Discount] DECIMAL(12,2), [CouponNo] INT NULL, [Eligible] BIT, [CreatedOn] DATETIME2(7)
);
INSERT #OrderTotal
SELECT o.[No],
       (SELECT MIN(so.[Status]) FROM #ShopOrder so WHERE so.[OrderNo] = o.[No]),
       t.[Subtotal],
       (SELECT SUM(so.[DeliveryFee]) FROM #ShopOrder so WHERE so.[OrderNo] = o.[No]),
       CASE WHEN c.[No] IS NULL OR t.[Subtotal] < c.[MinimumOrder] THEN 0
            WHEN c.[DiscountType] = 0 THEN ROUND(t.[Subtotal] * c.[DiscountValue] / 100, 2)
            ELSE c.[DiscountValue] END,
       c.[No],
       CASE WHEN EXISTS (SELECT 1 FROM #ShopOrder so INNER JOIN #Shop s ON s.[No] = so.[ShopNo] WHERE so.[OrderNo] = o.[No] AND s.[LoyaltyEnabled] = 0) THEN 0 ELSE 1 END,
       DATEADD(MINUTE, -(o.[DaysAgo] * 1440 + 360), @Now)
FROM #Order o
     CROSS APPLY (SELECT SUM(l.[LineTotal]) AS [Subtotal] FROM #Line l WHERE l.[OrderNo] = o.[No]) t
     LEFT JOIN #Coupon c ON c.[Code] = o.[CouponCode];

BEGIN TRANSACTION;

-- ---------------------------------------------------------------------------------------------------------------
-- Accounts: roles and confirmed emails for the demo users (the accounts themselves come from the API).
-- ---------------------------------------------------------------------------------------------------------------
UPDATE [dbo].[Users] SET [EmailConfirmed] = 1, [UpdatedOn] = @Now WHERE [Id] IN (@Customer, @Owner, @Staff) AND [EmailConfirmed] = 0;

INSERT [dbo].[UserRoles] ([UserId], [RoleId], [CreatedBy])
SELECT u.[UserId], r.[Id], u.[UserId]
FROM (VALUES (@Owner, N'SHOPOWNER'), (@Staff, N'SHOPSTAFF')) AS u ([UserId], [RoleName])
     INNER JOIN [dbo].[Roles] r ON r.[NormalizedName] = u.[RoleName] AND r.[IsDeleted] = 0
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[UserRoles] x WHERE x.[UserId] = u.[UserId] AND x.[RoleId] = r.[Id]);

-- ---------------------------------------------------------------------------------------------------------------
-- Shops, branches, delivery zones, slots, memberships and loyalty programs.
-- ---------------------------------------------------------------------------------------------------------------
INSERT [dbo].[Shops] ([Id], [Name], [Slug], [Description], [OwnerUserId], [Status], [PlatformFeePercent], [CreatedBy])
SELECT s.[Id], s.[Name], s.[Slug], s.[Description], @Owner, 1, s.[Fee], @Owner
FROM #Shop s
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Shops] x WHERE x.[Id] = s.[Id] OR x.[Slug] = s.[Slug]);

INSERT [dbo].[ShopBranches] ([Id], [ShopId], [Name], [AddressLine], [City], [PostalCode], [Latitude], [Longitude], [CreatedBy])
SELECT b.[Id], s.[Id], b.[Name], b.[AddressLine], b.[City], b.[PostalCode], b.[Latitude], b.[Longitude], @Owner
FROM #Branch b INNER JOIN #Shop s ON s.[No] = b.[ShopNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ShopBranches] x WHERE x.[Id] = b.[Id]);

INSERT [dbo].[DeliveryZones] ([Id], [ShopBranchId], [Name], [PostalCode], [DeliveryFee], [MinimumOrder], [CreatedBy])
SELECT z.[Id], b.[Id], z.[Name], z.[PostalCode], z.[Fee], z.[MinimumOrder], @Owner
FROM #Zone z INNER JOIN #Branch b ON b.[No] = z.[BranchNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[DeliveryZones] x WHERE x.[Id] = z.[Id]);

INSERT [dbo].[DeliverySlots] ([Id], [ShopBranchId], [StartsAt], [EndsAt], [Capacity], [CreatedBy])
SELECT CONVERT(UNIQUEIDENTIFIER, '13000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), b.[No] * 10 + t.[Seq]), 12)),
       b.[Id], t.[StartsAt], t.[EndsAt], t.[Capacity], @Owner
FROM #Branch b CROSS JOIN #SlotTemplate t
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[DeliverySlots] x
                  WHERE x.[Id] = CONVERT(UNIQUEIDENTIFIER, '13000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), b.[No] * 10 + t.[Seq]), 12)));

INSERT [dbo].[ShopMemberships] ([Id], [ShopId], [UserId], [RoleName], [CreatedBy])
SELECT m.[Id], s.[Id], @Staff, m.[RoleName], @Owner
FROM (VALUES (CONVERT(UNIQUEIDENTIFIER, '14000000-0000-4000-8000-000000000001'), 1, N'Staff'),
             (CONVERT(UNIQUEIDENTIFIER, '14000000-0000-4000-8000-000000000002'), 2, N'Manager')) AS m ([Id], [ShopNo], [RoleName])
     INNER JOIN #Shop s ON s.[No] = m.[ShopNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ShopMemberships] x WHERE x.[Id] = m.[Id] OR (x.[ShopId] = s.[Id] AND x.[UserId] = @Staff));

INSERT [dbo].[ShopLoyaltyPrograms] ([Id], [ShopId], [Enabled], [CreatedBy])
SELECT CONVERT(UNIQUEIDENTIFIER, '91000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), s.[No]), 12)), s.[Id], s.[LoyaltyEnabled], @Owner
FROM #Shop s
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ShopLoyaltyPrograms] x WHERE x.[ShopId] = s.[Id]);

-- ---------------------------------------------------------------------------------------------------------------
-- Catalog and stock.
-- ---------------------------------------------------------------------------------------------------------------
INSERT [dbo].[Products] ([Id], [ShopId], [CategoryId], [Name], [Description], [Origin], [Season], [Grade], [PackedOn], [StorageInstructions], [CreatedBy])
SELECT p.[Id], s.[Id], c.[Id], p.[Name], p.[Description], p.[Origin], p.[Season], p.[Grade], @Today, p.[Storage], @Owner
FROM #Product p
     INNER JOIN #Shop s ON s.[No] = p.[ShopNo]
     INNER JOIN [dbo].[Categories] c ON c.[Slug] = p.[CategorySlug] AND c.[IsDeleted] = 0
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Products] x WHERE x.[Id] = p.[Id]);

INSERT [dbo].[ProductVariants] ([Id], [ProductId], [SKU], [UnitName], [UnitQuantity], [UnitPrice], [CurrencyCode], [IsDefault], [CreatedBy])
SELECT v.[Id], p.[Id], v.[Sku], v.[UnitName], v.[UnitQuantity], v.[UnitPrice], 'INR',
       CASE WHEN v.[No] = MIN(v.[No]) OVER (PARTITION BY v.[ProductCode]) THEN 1 ELSE 0 END, @Owner
FROM #Variant v INNER JOIN #Product p ON p.[Code] = v.[ProductCode]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ProductVariants] x WHERE x.[Id] = v.[Id] OR x.[SKU] = v.[Sku]);

INSERT [dbo].[Inventory] ([Id], [ShopBranchId], [ProductVariantId], [QuantityOnHand], [ReorderLevel], [CreatedBy])
SELECT CONVERT(UNIQUEIDENTIFIER, '22000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), st.[BranchNo] * 1000 + st.[VariantNo]), 12)),
       b.[Id], v.[Id], st.[OnHand], 10, @Owner
FROM #Stock st INNER JOIN #Branch b ON b.[No] = st.[BranchNo] INNER JOIN #Variant v ON v.[No] = st.[VariantNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Inventory] x WHERE x.[ShopBranchId] = b.[Id] AND x.[ProductVariantId] = v.[Id]);

-- Opening stock movement per stock row (on hand plus what the demo orders sold), so movements add up to the quantity on hand.
INSERT [dbo].[StockMovements] ([Id], [InventoryId], [QuantityChange], [Reason], [Notes], [ChangedByUserId], [CreatedBy])
SELECT CONVERT(UNIQUEIDENTIFIER, '80000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), st.[BranchNo] * 1000 + st.[VariantNo]), 12)),
       i.[Id], st.[OnHand] + st.[Sold], N'Restock', N'Opening stock', @Owner, @Owner
FROM #Stock st INNER JOIN #Branch b ON b.[No] = st.[BranchNo] INNER JOIN #Variant v ON v.[No] = st.[VariantNo]
     INNER JOIN [dbo].[Inventory] i ON i.[ShopBranchId] = b.[Id] AND i.[ProductVariantId] = v.[Id]
WHERE st.[OnHand] + st.[Sold] > 0
  AND NOT EXISTS (SELECT 1 FROM [dbo].[StockMovements] x
                  WHERE x.[Id] = CONVERT(UNIQUEIDENTIFIER, '80000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), st.[BranchNo] * 1000 + st.[VariantNo]), 12)));

INSERT [dbo].[Coupons] ([Id], [ShopId], [Code], [DiscountType], [DiscountValue], [MinimumOrder], [StartsAt], [EndsAt], [UsageLimit], [CreatedBy])
SELECT c.[Id], s.[Id], c.[Code], c.[DiscountType], c.[DiscountValue], c.[MinimumOrder], DATEADD(DAY, c.[StartDays], @Now), DATEADD(DAY, c.[EndDays], @Now), c.[UsageLimit], @Owner
FROM #Coupon c LEFT JOIN #Shop s ON s.[No] = c.[ShopNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Coupons] x WHERE x.[Id] = c.[Id] OR x.[Code] = c.[Code]);

-- ---------------------------------------------------------------------------------------------------------------
-- GST (demo values only, not tax advice): a rate and HSN code per product, a GSTIN and delivery SAC per branch.
-- Prices include GST. Every demo branch sells from Maharashtra (state code 27), so Maharashtra deliveries split into CGST and SGST.
-- The GSTINs are made-up values that only match the format the API accepts (27 + 5 letters + 4 digits + letter + 1Z + check character).
-- ---------------------------------------------------------------------------------------------------------------
CREATE TABLE #ProductTax ([Code] VARCHAR(20), [HsnCode] NVARCHAR(8), [GstRate] DECIMAL(5,2));
INSERT #ProductTax ([Code], [HsnCode], [GstRate]) VALUES
('TOMATO', N'0702', 0), ('ONION', N'0703', 0), ('POTATO', N'0701', 0), ('SPINACH', N'0709', 0), ('CAULI', N'0704', 0),
('CARROT', N'0706', 0), ('BHINDI', N'0709', 0), ('CAPSI', N'0709', 0), ('CUCUM', N'0707', 0), ('CORIA', N'0709', 0),
('BANANA', N'0803', 0), ('APPLE', N'0808', 0), ('MANGO', N'0804', 0), ('POMEG', N'0810', 0), ('GRAPES', N'0806', 0),
('PAPAYA', N'0807', 0), ('WMELON', N'0807', 0), ('ORANGE', N'0805', 0),
('MILKF', N'0401', 0), ('MILKT', N'0401', 0), ('CURD', N'0403', 5), ('PANEER', N'0406', 5), ('BUTTER', N'0405', 12), ('GHEE', N'0405', 12),
('BREADW', N'1905', 0), ('BREADM', N'1905', 5), ('PAV', N'1905', 0), ('CROIS', N'1905', 18), ('MUFFIN', N'1905', 18),
('CHAAS', N'0403', 5), ('COCONUT', N'2202', 12), ('COLDCOF', N'2202', 18),
('BASMATI', N'1006', 5), ('TOOR', N'0713', 5), ('ATTA', N'1101', 5), ('MOONG', N'0713', 5),
('TURMERIC', N'0910', 5), ('CHILLI', N'0904', 5), ('CUMIN', N'0909', 5), ('GARAMM', N'0910', 5), ('PEPPER', N'0904', 5),
('BHUJIA', N'2106', 12), ('KHAKHRA', N'1905', 12), ('MAKHANA', N'2008', 12), ('TEA', N'0902', 5);

INSERT [dbo].[ProductTaxSettings] ([ProductId], [HsnCode], [GstRate], [CreatedBy])
SELECT p.[Id], t.[HsnCode], t.[GstRate], @Owner
FROM #ProductTax t INNER JOIN #Product p ON p.[Code] = t.[Code]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ProductTaxSettings] x WHERE x.[ProductId] = p.[Id]);

INSERT [dbo].[BranchTaxSettings] ([BranchId], [Gstin], [DeliveryGstRate], [DeliverySacCode], [UseUtgst], [CreatedBy])
SELECT b.[Id], N'27FRSHC' + RIGHT('0000' + CONVERT(VARCHAR(4), b.[No]), 4) + CHAR(64 + b.[No]) + N'1Z5', 18, N'996812', 0, @Owner
FROM #Branch b
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[BranchTaxSettings] x WHERE x.[BranchId] = b.[Id]);

DROP TABLE #ProductTax;

-- ---------------------------------------------------------------------------------------------------------------
-- Customer data: addresses, wishlists, notifications.
-- ---------------------------------------------------------------------------------------------------------------
INSERT [dbo].[Addresses] ([Id], [UserId], [Label], [RecipientName], [Phone], [AddressLine], [City], [PostalCode], [StateCode], [DeliveryInstructions], [IsDefault], [CreatedBy])
SELECT a.[Id], @Customer, a.[Label], a.[RecipientName], a.[Phone], a.[AddressLine], a.[City], a.[PostalCode], a.[StateCode], a.[Instructions], a.[IsDefault], @Customer
FROM #Address a
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Addresses] x WHERE x.[Id] = a.[Id]);

INSERT [dbo].[Wishlists] ([Id], [UserId], [Name], [ReminderOn], [RepeatDays], [CreatedBy])
SELECT w.[Id], @Customer, w.[Name], CASE WHEN w.[ReminderDays] IS NULL THEN NULL ELSE DATEADD(DAY, w.[ReminderDays], @Today) END, w.[RepeatDays], @Customer
FROM #Wishlist w
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Wishlists] x WHERE x.[Id] = w.[Id] OR (x.[UserId] = @Customer AND x.[Name] = w.[Name]));

INSERT [dbo].[WishlistItems] ([Id], [WishlistId], [ProductId], [ProductVariantId], [Quantity], [CreatedBy])
SELECT wi.[Id], w.[Id], p.[Id], v.[Id], wi.[Quantity], @Customer
FROM #WishItem wi
     INNER JOIN #Wishlist w ON w.[No] = wi.[WishlistNo]
     INNER JOIN #Product p ON p.[Code] = wi.[ProductCode]
     INNER JOIN #Variant v ON v.[No] = (SELECT MIN(x.[No]) FROM #Variant x WHERE x.[ProductCode] = wi.[ProductCode])
WHERE EXISTS (SELECT 1 FROM [dbo].[Wishlists] x WHERE x.[Id] = w.[Id])
  AND NOT EXISTS (SELECT 1 FROM [dbo].[WishlistItems] x WHERE x.[Id] = wi.[Id] OR (x.[WishlistId] = w.[Id] AND x.[ProductId] = p.[Id]));

INSERT [dbo].[Notifications] ([Id], [UserId], [ProductId], [Title], [Message], [ReadAt], [CreatedBy])
SELECT n.[Id], CASE n.[Recipient] WHEN 'C' THEN @Customer ELSE @Owner END, p.[Id], n.[Title], n.[Message], CASE WHEN n.[IsRead] = 1 THEN @Now END, @Owner
FROM #Note n LEFT JOIN #Product p ON p.[Code] = n.[ProductCode]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Notifications] x WHERE x.[Id] = n.[Id]);

-- ---------------------------------------------------------------------------------------------------------------
-- Orders, shop orders, items, payments, coupon usage, status history, loyalty points, stock movements and reviews.
-- ---------------------------------------------------------------------------------------------------------------
INSERT [dbo].[Orders] ([Id], [OrderNumber], [UserId], [AddressId], [OrderStatus], [PaymentStatus], [Subtotal], [DeliveryFee], [DiscountAmount], [RewardsRedeemed], [RewardsEligible], [GrandTotal], [CurrencyCode], [CreatedBy], [CreatedOn])
SELECT o.[Id], N'FC' + UPPER(LEFT(REPLACE(CONVERT(VARCHAR(36), o.[Id]), '-', ''), 20)), @Customer, a.[Id], t.[OrderStatus], o.[PayStatus],
       t.[Subtotal], t.[DeliveryFee], t.[Discount], 0, t.[Eligible], t.[Subtotal] + t.[DeliveryFee] - t.[Discount], 'INR', @Customer, t.[CreatedOn]
FROM #Order o INNER JOIN #OrderTotal t ON t.[OrderNo] = o.[No] INNER JOIN #Address a ON a.[No] = o.[AddressNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Orders] x WHERE x.[Id] = o.[Id]);

INSERT [dbo].[ShopOrders] ([Id], [OrderId], [ShopId], [ShopBranchId], [DeliverySlotId], [DeliveryDate], [Status], [DeliveryFee], [DeliveryInstructions], [CreatedBy], [CreatedOn])
SELECT so.[Id], o.[Id], s.[Id], b.[Id],
       CONVERT(UNIQUEIDENTIFIER, '13000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), so.[BranchNo] * 10 + so.[SlotSeq]), 12)),
       DATEADD(DAY, 1 - od.[DaysAgo], @Today), so.[Status], so.[DeliveryFee], so.[Instructions], @Customer, t.[CreatedOn]
FROM #ShopOrder so
     INNER JOIN #Order o ON o.[No] = so.[OrderNo]
     INNER JOIN #Order od ON od.[No] = o.[No]
     INNER JOIN #OrderTotal t ON t.[OrderNo] = o.[No]
     INNER JOIN #Shop s ON s.[No] = so.[ShopNo]
     INNER JOIN #Branch b ON b.[No] = so.[BranchNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ShopOrders] x WHERE x.[Id] = so.[Id] OR (x.[OrderId] = o.[Id] AND x.[ShopId] = s.[Id]));

INSERT [dbo].[OrderItems] ([Id], [ShopOrderId], [ProductVariantId], [ProductName], [UnitName], [Origin], [Season], [Grade], [PackedOn], [StorageInstructions], [Quantity], [UnitPrice], [LineTotal], [SubstitutionPreference], [CreatedBy], [CreatedOn])
SELECT ol.[Id], so.[Id], v.[Id], p.[Name], v.[UnitName], p.[Origin], p.[Season], p.[Grade], CONVERT(DATE, t.[CreatedOn]), p.[Storage], l.[Quantity], l.[UnitPrice], l.[LineTotal], 0, @Customer, t.[CreatedOn]
FROM #OrderLine ol
     INNER JOIN #Line l ON l.[No] = ol.[No]
     INNER JOIN #Product p ON p.[No] = l.[ProductNo]
     INNER JOIN #Variant v ON v.[No] = l.[VariantNo]
     INNER JOIN #ShopOrder so ON so.[OrderNo] = l.[OrderNo] AND so.[ShopNo] = l.[ShopNo]
     INNER JOIN #OrderTotal t ON t.[OrderNo] = l.[OrderNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[OrderItems] x WHERE x.[Id] = ol.[Id]);

INSERT [dbo].[Payments] ([Id], [OrderId], [Method], [Status], [Amount], [GatewayReference], [GatewayOrderId], [PaidAt], [CreatedBy], [CreatedOn])
SELECT CONVERT(UNIQUEIDENTIFIER, '63000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), o.[No]), 12)),
       o.[Id], o.[PayMethod], o.[PayStatus], t.[Subtotal] + t.[DeliveryFee] - t.[Discount],
       CASE WHEN o.[PayMethod] = 1 AND o.[PayStatus] = 1 THEN N'pay_DEMO' + RIGHT('000000' + CONVERT(VARCHAR(6), o.[No]), 6) END,
       CASE WHEN o.[PayMethod] = 1 THEN N'order_DEMO' + RIGHT('000000' + CONVERT(VARCHAR(6), o.[No]), 6) END,
       CASE WHEN o.[PayStatus] <> 1 THEN NULL
            WHEN o.[PayMethod] = 1 THEN DATEADD(MINUTE, 5, t.[CreatedOn])
            ELSE DATEADD(MINUTE, 300, t.[CreatedOn]) END,
       @Customer, t.[CreatedOn]
FROM #Order o INNER JOIN #OrderTotal t ON t.[OrderNo] = o.[No]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Payments] x WHERE x.[Id] = CONVERT(UNIQUEIDENTIFIER, '63000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), o.[No]), 12)));

INSERT [dbo].[CouponUsage] ([Id], [CouponId], [OrderId], [UserId], [DiscountAmount], [UsedAt], [CreatedBy], [CreatedOn])
SELECT CONVERT(UNIQUEIDENTIFIER, '31000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), o.[No]), 12)),
       c.[Id], o.[Id], @Customer, t.[Discount], t.[CreatedOn], @Customer, t.[CreatedOn]
FROM #Order o
     INNER JOIN #OrderTotal t ON t.[OrderNo] = o.[No]
     INNER JOIN #Coupon c ON c.[No] = t.[CouponNo]
WHERE t.[Discount] > 0 AND t.[OrderStatus] <> 6
  AND NOT EXISTS (SELECT 1 FROM [dbo].[CouponUsage] x WHERE x.[CouponId] = c.[Id] AND x.[OrderId] = o.[Id]);

-- One history row per status a shop order went through; a cancelled one only has New and Cancelled.
INSERT [dbo].[OrderStatusHistory] ([Id], [OrderId], [ShopOrderId], [Status], [Note], [CustomerNote], [ChangedByUserId], [CreatedBy], [CreatedOn])
SELECT CONVERT(UNIQUEIDENTIFIER, '64000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), so.[No] * 10 + n.[S]), 12)),
       o.[Id], so.[Id], n.[S],
       CHOOSE(n.[S] + 1, N'Order placed', N'Order confirmed by the shop', N'Packing started', N'Packed and ready for dispatch', N'Handed to the delivery partner', N'Delivered to the customer', N'Order cancelled by the customer'),
       CHOOSE(n.[S] + 1, N'We received your order.', N'The shop confirmed your order.', N'Your items are being packed.', N'Your order is ready.', N'Your order is on its way.', N'Your order was delivered.', N'Your order was cancelled.'),
       CASE WHEN n.[S] IN (0, 6) THEN @Customer WHEN n.[S] % 2 = 1 THEN @Owner ELSE @Staff END,
       CASE WHEN n.[S] IN (0, 6) THEN @Customer WHEN n.[S] % 2 = 1 THEN @Owner ELSE @Staff END,
       DATEADD(MINUTE, CASE WHEN n.[S] = 6 THEN 60 ELSE n.[S] * 60 END, t.[CreatedOn])
FROM #ShopOrder so
     INNER JOIN #Order o ON o.[No] = so.[OrderNo]
     INNER JOIN #OrderTotal t ON t.[OrderNo] = o.[No]
     CROSS JOIN (VALUES (0), (1), (2), (3), (4), (5), (6)) AS n ([S])
WHERE ((so.[Status] <> 6 AND n.[S] <= so.[Status]) OR (so.[Status] = 6 AND n.[S] IN (0, 6)))
  AND NOT EXISTS (SELECT 1 FROM [dbo].[OrderStatusHistory] x
                  WHERE x.[Id] = CONVERT(UNIQUEIDENTIFIER, '64000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), so.[No] * 10 + n.[S]), 12)));

-- Loyalty points earned on delivered orders of shops that run a loyalty program (one point per 100 rupees paid).
INSERT [dbo].[LoyaltyLedger] ([Id], [UserId], [OrderId], [OrderNumber], [Kind], [Points], [NoteCode], [CreatedBy], [CreatedOn])
SELECT CONVERT(UNIQUEIDENTIFIER, '90000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), o.[No]), 12)),
       @Customer, o.[Id], N'FC' + UPPER(LEFT(REPLACE(CONVERT(VARCHAR(36), o.[Id]), '-', ''), 20)), 1,
       CONVERT(INT, FLOOR((t.[Subtotal] - t.[Discount]) / 100)), N'loyalty_earn_note', @Customer, DATEADD(MINUTE, 300, t.[CreatedOn])
FROM #Order o INNER JOIN #OrderTotal t ON t.[OrderNo] = o.[No]
WHERE t.[OrderStatus] = 5 AND t.[Eligible] = 1 AND FLOOR((t.[Subtotal] - t.[Discount]) / 100) > 0
  AND NOT EXISTS (SELECT 1 FROM [dbo].[LoyaltyLedger] x WHERE x.[Id] = CONVERT(UNIQUEIDENTIFIER, '90000000-0000-4000-8000-' + RIGHT('000000000000' + CONVERT(VARCHAR(12), o.[No]), 12)));

-- Sale movements for every order line, and the matching return to stock when the order was cancelled.
INSERT [dbo].[StockMovements] ([Id], [InventoryId], [QuantityChange], [Reason], [Notes], [ChangedByUserId], [CreatedBy], [CreatedOn])
SELECT CONVERT(UNIQUEIDENTIFIER, CASE m.[Kind] WHEN 'S' THEN '81000000-0000-4000-8000-' ELSE '82000000-0000-4000-8000-' END + RIGHT('000000000000' + CONVERT(VARCHAR(12), ol.[No]), 12)),
       i.[Id], CASE m.[Kind] WHEN 'S' THEN -l.[Quantity] ELSE l.[Quantity] END, CASE m.[Kind] WHEN 'S' THEN N'Sale' ELSE N'Cancellation' END,
       N'Demo order', @Owner, @Owner, DATEADD(MINUTE, 30, t.[CreatedOn])
FROM #OrderLine ol
     INNER JOIN #Line l ON l.[No] = ol.[No]
     INNER JOIN #ShopOrder so ON so.[OrderNo] = l.[OrderNo] AND so.[ShopNo] = l.[ShopNo]
     INNER JOIN #OrderTotal t ON t.[OrderNo] = l.[OrderNo]
     INNER JOIN #Branch b ON b.[No] = so.[BranchNo]
     INNER JOIN #Variant v ON v.[No] = l.[VariantNo]
     INNER JOIN [dbo].[Inventory] i ON i.[ShopBranchId] = b.[Id] AND i.[ProductVariantId] = v.[Id]
     CROSS JOIN (VALUES ('S'), ('C')) AS m ([Kind])
WHERE (m.[Kind] = 'S' OR so.[Status] = 6)
  AND NOT EXISTS (SELECT 1 FROM [dbo].[StockMovements] x
                  WHERE x.[Id] = CONVERT(UNIQUEIDENTIFIER, CASE m.[Kind] WHEN 'S' THEN '81000000-0000-4000-8000-' ELSE '82000000-0000-4000-8000-' END + RIGHT('000000000000' + CONVERT(VARCHAR(12), ol.[No]), 12)));

INSERT [dbo].[Reviews] ([Id], [ProductId], [UserId], [OrderItemId], [Rating], [Comment], [CreatedBy], [CreatedOn])
SELECT r.[Id], p.[Id], @Customer, ol.[Id], r.[Rating], r.[Comment], @Customer, DATEADD(DAY, 1, t.[CreatedOn])
FROM #Review r
     INNER JOIN #Product p ON p.[Code] = r.[ProductCode]
     INNER JOIN #OrderLine ol ON ol.[OrderNo] = r.[OrderNo] AND ol.[ProductCode] = r.[ProductCode]
     INNER JOIN #OrderTotal t ON t.[OrderNo] = r.[OrderNo]
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Reviews] x WHERE x.[Id] = r.[Id] OR (x.[UserId] = @Customer AND x.[OrderItemId] = ol.[Id]));

COMMIT TRANSACTION;

PRINT N'FreshCart demo data loaded: 3 shops, 4 branches, 45 products with GST settings, 5 coupons, 7 orders. Running the script again changes nothing.';

DROP TABLE #Shop, #Branch, #Zone, #SlotTemplate, #Product, #Variant, #Coupon, #Address, #Order, #ShopOrder, #OrderLine, #Review, #Wishlist, #WishItem, #Note, #Stock, #Line, #OrderTotal;
