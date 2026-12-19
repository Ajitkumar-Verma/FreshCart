CREATE PROCEDURE dbo.Substitution_List
(
    @ShopOrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT   Id,
             ShopOrderId,
             OrderItemId,
             ProductVariantId,
             OriginalProductName,
             ProductName,
             UnitName,
             Quantity,
             UnitPrice,
             Reason,
             Status,
             CreatedOn,
             DecidedOn,
             PreviousGrandTotal,
             ProposedGrandTotal,
             GstRate,
             HsnCode
    FROM     dbo.SubstitutionProposals
    WHERE    ShopOrderId = @ShopOrderId
    ORDER BY CreatedOn DESC;
END
