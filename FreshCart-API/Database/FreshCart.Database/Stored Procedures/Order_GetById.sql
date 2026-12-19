CREATE PROCEDURE dbo.Order_GetById
(
    @OrderId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT purchase.Id,
           purchase.UserId,
           purchase.RewardsRedeemed,
           purchase.RewardsEligible,
           purchase.OrderNumber,
           purchase.OrderStatus,
           purchase.PaymentStatus,
           purchase.Subtotal,
           purchase.DeliveryFee,
           purchase.DiscountAmount,
           purchase.GrandTotal,
           purchase.CurrencyCode,
           purchase.CreatedOn,
           (SELECT   TOP (1) payment.Method
            FROM     dbo.Payments AS payment
            WHERE    payment.OrderId = purchase.Id
                     AND payment.IsDeleted = @IsDeleted
            ORDER BY payment.InternalId DESC) AS PaymentMethod,
           TRY_CONVERT (DECIMAL (12, 2), JSON_VALUE(document.SnapshotJson, '$.Tax.TaxAmount')) AS IncludedGstAmount
    FROM   dbo.Orders AS purchase WITH (UPDLOCK, HOLDLOCK)
           LEFT OUTER JOIN
           dbo.OrderDocumentCurrent AS document
           ON document.OrderId = purchase.Id
              AND document.IsDeleted = @IsDeleted
    WHERE  purchase.Id = @OrderId
           AND (@UserId IS NULL
                OR purchase.UserId = @UserId)
           AND purchase.IsDeleted = @IsDeleted;
END
