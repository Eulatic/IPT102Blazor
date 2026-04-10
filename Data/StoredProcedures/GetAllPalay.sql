CREATE PROCEDURE [dbo].[GetAllPalay]
	AS
BEGIN
    SET NOCOUNT ON;

    SELECT PalayId,
           PalayCode,
           PalayTitle,
           PalayCredit,
           DateCreated
    FROM Palay
    ORDER BY DateCreated DESC;
END
GO