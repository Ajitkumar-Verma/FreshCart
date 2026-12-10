CREATE PROCEDURE dbo.Substitution_Decide @Id UNIQUEIDENTIFIER,@Status TINYINT,@ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 IF @Status = 1 AND NOT EXISTS (
 SELECT 1 FROM dbo.SubstitutionProposals proposal
 JOIN dbo.OrderItems item ON item.Id=proposal.OrderItemId
 JOIN dbo.ProductVariants oldVariant ON oldVariant.Id=item.ProductVariantId
 JOIN dbo.ProductVariants newVariant ON newVariant.Id=proposal.ProductVariantId
 JOIN dbo.ProductTaxSettings oldTax ON oldTax.ProductId=oldVariant.ProductId AND oldTax.IsDeleted=0
 JOIN dbo.ProductTaxSettings newTax ON newTax.ProductId=newVariant.ProductId AND newTax.IsDeleted=0
 WHERE proposal.Id=@Id AND proposal.UnitPrice=item.UnitPrice
 AND oldTax.GstRate=newTax.GstRate AND ISNULL(oldTax.HsnCode,'')=ISNULL(newTax.HsnCode,''))
 BEGIN
 SELECT CONVERT(bit,0); RETURN;
 END;
 UPDATE dbo.SubstitutionProposals SET Status=@Status,DecidedBy=@ActorUserId,DecidedOn=SYSUTCDATETIME()
 WHERE Id=@Id AND Status=0 AND @Status IN(1,2);
 SELECT CONVERT(bit,CASE WHEN @@ROWCOUNT=1 THEN 1 ELSE 0 END);
END;
