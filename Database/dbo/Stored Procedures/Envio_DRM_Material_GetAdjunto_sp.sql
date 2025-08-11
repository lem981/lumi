CREATE PROC [dbo].[Envio_DRM_Material_GetAdjunto_sp] 
    @IdSiplac INT 
AS 
	SELECT [DocumentoPDF]
	FROM   [dbo].[MaterialAcademico]  WITH (NOLOCK)	
	WHERE  ([Id] = @IdSiplac ) 

