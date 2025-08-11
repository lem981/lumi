CREATE PROC [dbo].[Envio_DRM_Destinatario_Ins_sp] 
    @IdEnvio int,
    @Activo bit,
	@Enviado bit,
	@IdUsuario INT,
	@IdUsuarioPublishing INT,
	@ParaUso VARCHAR(200),
	@Institucion VARCHAR(200)
AS
	INSERT INTO [dbo].[Envio_DRM_Destinatario] ([IdEnvio], [Activo],  Enviado, IdUsuario,IdUsuarioPublishing, ParaUso, Institucion)
	SELECT  @IdEnvio, @Activo, @Enviado,  @IdUsuario,@IdUsuarioPublishing, @ParaUso,@Institucion
	
	SELECT SCOPE_IDENTITY()

