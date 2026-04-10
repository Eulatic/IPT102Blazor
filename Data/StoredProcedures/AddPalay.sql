CREATE PROCEDURE [dbo].[AddPalay]
	@PalayId NVARCHAR(50),
    @PalayCode NVARCHAR(50),
    @PalayTitle NVARCHAR(150),
    @PalayCredit DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Palay (PalayId, PalayCode, PalayTitle, PalayCredit)
    VALUES (@PalayId, @PalayCode, @PalayTitle, @PalayCredit);
END
GO