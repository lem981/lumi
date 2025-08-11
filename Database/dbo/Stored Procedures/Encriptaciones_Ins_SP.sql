
CREATE PROCEDURE [dbo].[Encriptaciones_Ins_SP]
	@IdMaterial INT,
	@FechaAlta DATETIME,
	@FechaOPN DATETIME,
	@FechaPDF DATETIME,
	@OpnGenerado INT,
	@PdfGenerado INT
	
AS
INSERT INTO [Encriptaciones]
           ([IdMaterial]
           ,[FechaAlta]
           ,[FechaOPN]
           ,[FechaPDF]
           ,[OpnGenerado]
           ,[PdfGenerado])
     VALUES
           (@IdMaterial
           ,@FechaAlta
           ,@FechaOPN
           ,@FechaPDF
           ,@OpnGenerado
           ,@PdfGenerado)
