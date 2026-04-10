CREATE PROCEDURE [dbo].[UpdatePalay]
	@PalayId NVARCHAR(50),
    @PalayCode NVARCHAR(50),
    @PalayTitle NVARCHAR(150),
    @PalayCredit DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Palay
    SET PalayCode = @PalayCode,
        PalayTitle = @PalayTitle,
        PalayCredit = @PalayCredit
    WHERE PalayId = @PalayId;
END
GO