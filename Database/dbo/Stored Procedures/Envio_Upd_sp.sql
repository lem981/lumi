CREATE PROC [dbo].[Envio_Upd_sp] 
    @IdEnvio int,
    @FechaCreacion datetime,
    @Materia varchar(200),
    @Modulo varchar(200),
    @Edicion varchar(200),
    @Programa varchar(200),
    @IdEstado int,
    @FechaEstado datetime,
	@LineaPrograma varchar(200),
	@TipoPrograma varchar(200),
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@IdLineaPrograma int,
	@IdTipoPrograma int,
	@MotivoUltimoRechazo varchar(8000),
	@UsuarioCreacion varchar(200),
	@UsuarioSecretaria varchar(200),
	@LinkFrontEnd varchar(200),
	@UsuarioModificacion varchar(200),
	@VersionCarpeta int,
	@CampusVirtual BIT,
	@LinkOneDrive VARCHAR(500),
	@UnicoModulo BIT,
	@UrlAulaVirtual VARCHAR(200),
	@PasswordAulaVirtual VARCHAR(200)
AS 
	UPDATE [dbo].[Envio]
	SET    [FechaCreacion] = @FechaCreacion, [Materia] = @Materia, [Modulo] = @Modulo, [Edicion] = @Edicion, [Programa] = @Programa, [IdEstado] = @IdEstado, [FechaEstado] = @FechaEstado,
		   [LineaPrograma] = @LineaPrograma, [TipoPrograma] = @TipoPrograma, [IdPrograma] = @IdPrograma, [IdModulo] = @IdModulo, [IdMateria] = @IdMateria, 
		   [IdLineaPrograma] = @IdLineaPrograma, [IdTipoPrograma] = @IdTipoPrograma, [MotivoUltimoRechazo] = @MotivoUltimoRechazo, [UsuarioCreacion] = @UsuarioCreacion, [UsuarioSecretaria] = @UsuarioSecretaria, [LinkFrontEnd]=@LinkFrontEnd, 
		   [UsuarioModificacion]=@UsuarioModificacion, [VersionCarpeta]=@VersionCarpeta, [CampusVirtual]= @CampusVirtual, [LinkOneDrive] = @LinkOneDrive, [UnicoModulo] = @UnicoModulo, [UrlAulaVirtual] = @UrlAulaVirtual, [PasswordAulaVirtual] = @PasswordAulaVirtual
	WHERE  [IdEnvio] = @IdEnvio
