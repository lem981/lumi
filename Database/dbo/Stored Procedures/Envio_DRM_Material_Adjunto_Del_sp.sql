

CREATE PROC [dbo].[Envio_DRM_Material_Adjunto_Del_sp] 
    @IdMaterial int
AS 

	DELETE
	FROM   [dbo].[Envio_DRM_Material_Adjunto]
	WHERE  [IdMaterial] = @IdMaterial

