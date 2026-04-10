CREATE PROCEDURE [dbo].[DeletePalay]
	@PalayId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Palay
    WHERE PalayId = @PalayId;
END
GO