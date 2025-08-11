-- Batch submitted through debugger: 1.sql|22|0|C:\Users\pbalogh\Desktop\Quita FileOpen\1.sql

CREATE PROC [dbo].[Envio_DRM_Destinatario_Upd_sp] 
    @IdEnvio int,
    @Activo bit,
	@Enviado bit,
	@IdDestinatario INT,
	@IdUsuario INT,
	@IdUsuarioPublishing INT,
	@ParaUso VARCHAR(200),
	@Institucion VARCHAR(200)
AS 
   
	 UPDATE [dbo].[Envio_DRM_Destinatario]
	SET     [IdEnvio] = @IdEnvio, [Activo] = @Activo, Enviado = @Enviado, IdUsuario = @IdUsuario, IdUsuarioPublishing = @IdUsuarioPublishing,ParaUso = @ParaUso, Institucion = @Institucion
	 WHERE IdDestinatario = @IdDestinatario    
	 AND [IdEnvio] = @IdEnvio
	 
