ALTER PROC [dbo].[Envio_Material_Del_sp] 
    @IdMaterial int
AS 
	DELETE
	FROM   [dbo].[Envio_Permiso]
	WHERE  [IdMaterial] = @IdMaterial


	DELETE
	FROM   [dbo].[Envio_Material]
	WHERE  [IdMaterial] = @IdMaterial
	
GO	
