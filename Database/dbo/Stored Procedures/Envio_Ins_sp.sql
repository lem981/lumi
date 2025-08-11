CREATE PROC [dbo].[Envio_Ins_sp] 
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
	@VersionCarpeta int,
	@CampusVirtual BIT,
	@LinkOneDrive VARCHAR(500),
	@UnicoModulo BIT,
	@UrlAulaVirtual VARCHAR(200),
	@PasswordAulaVirtual VARCHAR(200)
AS 
	INSERT INTO [dbo].[Envio] ([FechaCreacion], [Materia], [Modulo], [Edicion], [Programa], [IdEstado], 
	[FechaEstado], [LineaPrograma], [TipoPrograma], [IdPrograma], [IdModulo], [IdMateria], [IdLineaPrograma], [IdTipoPrograma], MotivoUltimoRechazo, UsuarioCreacion, UsuarioSecretaria,LinkFrontEnd,[VersionCarpeta],[CampusVirtual], [LinkOneDrive], [UnicoModulo], [UrlAulaVirtual], [PasswordAulaVirtual])
	SELECT @FechaCreacion, @Materia, @Modulo, @Edicion, @Programa, @IdEstado, @FechaEstado, @LineaPrograma , @TipoPrograma, @IdPrograma, @IdModulo, @IdMateria ,
	@IdLineaPrograma ,@IdTipoPrograma, @MotivoUltimoRechazo, @UsuarioCreacion, @UsuarioSecretaria, @LinkFrontEnd,@VersionCarpeta, @CampusVirtual, @LinkOneDrive, @UnicoModulo, @UrlAulaVirtual,@PasswordAulaVirtual
	
	SELECT SCOPE_IDENTITY()

