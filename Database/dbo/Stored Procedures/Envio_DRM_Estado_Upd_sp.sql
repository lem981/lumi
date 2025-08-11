CREATE PROC [dbo].[Envio_DRM_Estado_Upd_sp] 
    @IdEstado int,
    @Nombre varchar(50)
AS
	UPDATE [dbo].[Envio_DRM_Estado]
	SET    [Nombre] = @Nombre
	WHERE  [IdEstado] = @IdEstado


