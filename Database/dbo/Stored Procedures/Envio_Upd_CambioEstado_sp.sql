CREATE  PROC [dbo].[Envio_Upd_CambioEstado_sp] 
    @IdEnvio int,
	@IdEstado int,
	@UsuarioSecretaria varchar(200)
AS 
	UPDATE [dbo].[Envio]
	SET     [IdEstado] = @IdEstado,
			[UsuarioSecretaria] = @UsuarioSecretaria
	WHERE  [IdEnvio] = @IdEnvio  
