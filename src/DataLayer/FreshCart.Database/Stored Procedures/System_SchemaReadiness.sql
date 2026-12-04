CREATE PROCEDURE dbo.System_SchemaReadiness
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST (CASE WHEN OBJECT_ID(N'dbo.CheckoutAttempts', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.PaymentWebhookEvents', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.ProductTaxSettings', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.BranchTaxSettings', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.ShipmentTracking', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.ReturnPolicies', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.ReturnRequests', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.SupportCases', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.SupportMessages', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.SupportAttachments', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.ReturnHistory', N'U') IS NOT NULL
                           AND OBJECT_ID(N'dbo.System_IndexReadiness', N'P') IS NOT NULL
                           AND OBJECT_ID(N'dbo.Browse_Orders', N'P') IS NOT NULL
                           AND OBJECT_ID(N'dbo.Account_SessionActive', N'P') IS NOT NULL
                           AND COL_LENGTH(N'dbo.AspNetUsers', N'EmailVerificationVersion') IS NOT NULL
                           AND COL_LENGTH(N'dbo.Payments', N'GatewayOrderId') IS NOT NULL
                           AND COL_LENGTH(N'dbo.Addresses', N'StateCode') IS NOT NULL THEN 1 ELSE 0 END AS BIT);
END;
