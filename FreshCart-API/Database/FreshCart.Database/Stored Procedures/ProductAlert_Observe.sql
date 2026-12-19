CREATE PROCEDURE dbo.ProductAlert_Observe
(
    @Id UNIQUEIDENTIFIER,
    @LastPrice DECIMAL (10, 2),
    @LastAvailable BIT,
    @NextCheckOn DATETIME2 (7),
    @LastCurrencyCode NVARCHAR (3),
    @LastNotifiedOn DATETIME2 (7)=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ProductAlerts
    SET    LastPrice        = @LastPrice,
           LastAvailable    = @LastAvailable,
           LastCurrencyCode = @LastCurrencyCode,
           NextCheckOn      = @NextCheckOn,
           LastNotifiedOn   = COALESCE (@LastNotifiedOn, LastNotifiedOn),
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  Id = @Id;
END
