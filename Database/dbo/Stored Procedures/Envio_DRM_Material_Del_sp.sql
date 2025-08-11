
CREATE PROC [dbo].[Envio_DRM_Material_Del_sp] 
    @IdMaterial int
AS 

	DELETE
	FROM   [dbo].[Envio_DRM_Material]
	WHERE  [IdMaterial] = @IdMaterial

