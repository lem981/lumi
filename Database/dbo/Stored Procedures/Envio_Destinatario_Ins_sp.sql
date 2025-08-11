

CREATE PROC [dbo].[Envio_Destinatario_Ins_sp] 
    @TipoDocumento varchar(10),
    @Documento varchar(20),
    @IdEnvio int,
    @Email varchar(100),
    @Apellido varchar(100),
    @Nombre varchar(100),
    @SegundoNombre varchar(100),
    @Activo bit,
	@EsOrigenCRM bit,
	@Enviado bit,
	@ADNickName varchar(200),
	@IdSiebel varchar(50),
	@Password varchar(200),
	@Excluido bit,
	@Equipo varchar(100)
AS
	INSERT INTO [dbo].[Envio_Destinatario] ([TipoDocumento], [Documento], [IdEnvio], [E-mail], [Apellido], [Nombre], [SegundoNombre], [Activo], EsOrigenCRM, Enviado, ADNickName, IdSiebel, [Password], [Excluido],[Equipo])
	SELECT @TipoDocumento, @Documento, @IdEnvio, @Email, @Apellido, @Nombre, @SegundoNombre, @Activo, @EsOrigenCRM, @Enviado, @ADNickName, @IdSiebel, @Password, @Excluido, @Equipo
	
	SELECT SCOPE_IDENTITY()
