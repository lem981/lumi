CREATE  PROC [dbo].[Envio_DRM_Upd_ActualizarVersion_sp] 
    @IdEnvio int,
	@VersionCarpeta int
	
AS 
	UPDATE [dbo].[Envio_DRM]
	SET     [VersionCarpeta]=@VersionCarpeta
	WHERE  [IdEnvio] = @IdEnvio  


