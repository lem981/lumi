CREATE  PROC [dbo].[Envio_DRM_Upd_CambioEstado_sp] 
    @IdEnvio int,
	@IdEstado int,
	@UsuarioSecretaria varchar(200)
AS 
	UPDATE [dbo].[Envio_DRM]
	SET     [IdEstado] = @IdEstado,
			[UsuarioSecretaria] = @UsuarioSecretaria
	WHERE  [IdEnvio] = @IdEnvio  
	
