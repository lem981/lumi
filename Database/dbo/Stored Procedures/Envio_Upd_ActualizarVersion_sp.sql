CREATE  PROC [dbo].[Envio_Upd_ActualizarVersion_sp] 
    @IdEnvio int,
	@VersionCarpeta int
	
AS 
	UPDATE [dbo].[Envio]
	SET     [VersionCarpeta]=@VersionCarpeta
	WHERE  [IdEnvio] = @IdEnvio  
