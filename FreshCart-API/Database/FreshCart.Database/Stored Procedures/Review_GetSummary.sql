CREATE PROCEDURE dbo.Review_GetSummary
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @Published BIT = 1;

    SELECT COUNT(*) AS ReviewCount,
           CAST (COALESCE (AVG(CAST (Rating AS DECIMAL (9, 4))), 0) AS DECIMAL (9, 4)) AS AverageRating
    FROM   dbo.Reviews
    WHERE  ProductId = @ProductId
           AND IsPublished = @Published
           AND IsDeleted = @IsDeleted;
END
