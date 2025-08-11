CREATE PROCEDURE [dbo].[Encriptaciones_GET_PDF_Pendientes_Sp]
AS
SELECT * FROM Encriptaciones WHERE PdfGenerado = 0
