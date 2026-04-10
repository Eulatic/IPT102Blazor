CREATE PROCEDURE [dbo].[SearchPalay]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM Palay
    WHERE PalayTitle LIKE '%' + @Keyword + '%'
       OR PalayCode LIKE '%' + @Keyword + '%'
    ORDER BY DateCreated DESC;
END
GO