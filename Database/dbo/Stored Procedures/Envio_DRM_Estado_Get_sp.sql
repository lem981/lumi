
CREATE PROC [dbo].[Envio_DRM_Estado_Get_sp] 
    @IdEstado INT
AS 
	SELECT [IdEstado], [Nombre] 
	FROM   [dbo].[Envio_DRM_Estado] 
	WHERE  ([IdEstado] = @IdEstado OR @IdEstado IS NULL) 
	
