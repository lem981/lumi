CREATE PROCEDURE [dbo].[Encriptaciones_Upd_Estado_PDF_Sp]
@Id INT,
@PdfGenerado INT
AS
UPDATE Encriptaciones SET PdfGenerado = @PdfGenerado, FechaPDF = GETDATE() WHERE Id = @Id
