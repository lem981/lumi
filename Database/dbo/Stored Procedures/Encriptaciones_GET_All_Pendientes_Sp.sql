CREATE PROCEDURE [dbo].[Encriptaciones_GET_All_Pendientes_Sp]
AS
SELECT * FROM Encriptaciones WHERE OpnGenerado = 0 OR PdfGenerado = 0
