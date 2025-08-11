-- Create proc estados
CREATE PROC [dbo].[Envio_DRM_Estado_Del_sp] 
    @IdEstado int
AS 
	DELETE
	FROM   [dbo].[Envio_DRM_Estado]
	WHERE  [IdEstado] = @IdEstado


