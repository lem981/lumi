CREATE PROC [dbo].[Envio_Get_Envios_sp] 
    @IdLineaPrograma int,
    @IdTipoPrograma int,
	@IdPrograma int,
	@Edicion varchar(200),
	@IdModulo int,
	@IdMateria int,
	@IdEnvio int,
	@IdEstado int,
	@IdEstado2 int,
	@UsuarioSecretaria varchar(200),
    @FechaDesde datetime
AS 
	SELECT [IdEnvio], [FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], [FechaEstado], LineaPrograma, TipoPrograma, IdPrograma, IdModulo, IdMateria, IdLineaPrograma, IdTipoPrograma, MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria, LinkFrontEnd, UsuarioModificacion,-1 as 'EstadoAnterior',[VersionCarpeta], [CampusVirtual], LinkOneDrive, UnicoModulo, UrlAulaVirtual, PasswordAulaVirtual
	FROM   [dbo].[Envio] 
	WHERE  ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	AND ([IdLineaPrograma] = @IdLineaPrograma OR @IdLineaPrograma IS NULL) 
	AND ([IdTipoPrograma] = @IdTipoPrograma OR @IdTipoPrograma IS NULL)
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL)
	AND ([Edicion] = @Edicion OR @Edicion IS NULL)
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL)
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL)
	AND (([IdEstado] = @IdEstado OR [IdEstado] = @IdEstado2) OR @IdEstado IS NULL)
	AND ([UsuarioSecretaria] = @UsuarioSecretaria OR @UsuarioSecretaria IS NULL)
	AND ([FechaCreacion] > @FechaDesde OR @FechaDesde IS NULL)

