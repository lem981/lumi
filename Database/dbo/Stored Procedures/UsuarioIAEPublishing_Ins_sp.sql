CREATE PROCEDURE [dbo].[UsuarioIAEPublishing_Ins_sp]
@Usuario_Login	varchar(50),
@Usuario_Password	varchar(200),
@Usuario_FechaUltimaModPass	datetime,
@Usuario_Nombre	varchar(100),
@Usuario_SegundoNombre varchar(100),
@Usuario_Apellido varchar(50),
@Usuario_Iniciales varchar(5),
@Usuario_Email varchar(100),
@Usuario_EmailAlternativo varchar(100),
@Usuario_Telefono varchar(20),
@Usuario_Celular	varchar(20),
@Aprobado_IAEP bit,
@Usuario_Activo bit,
@Usuario_Bloqueado bit,
@Usuario_CantIntentosFallidos int,
@ExcentoDoNotCopy bit,
@Id_TipoDocumento int,
@NumeroDocumento	varchar(50),
@Id_TipoUsuario int,
@PagoDiferido bit,
@RestoParametrosSeguridad	nchar(10),
@Usuario_UsuarioNT	varchar(100),
@Genero int,
@Escuela varchar(150),
@Facultad varchar(150),
@Cargo varchar(150),
@PaginaWeb varchar(max)
AS
BEGIN TRANSACTION

--valido que no se repita el mail
IF EXISTS ( SELECT * FROM UsuarioIAEPublishing where usuario_email = @Usuario_Email )
BEGIN 
	RAISERROR ('Ya existe un usuario con la dirección de mail ingresada.',16,1)
END
ELSE
BEGIN
	----Profesor
	--IF @Id_TipoUsuario = 4
	--begin
	--set @ExcentoDoNotCopy=1
	--END
	
	SELECT @ExcentoDoNotCopy = ExcentoDoNotCopy FROM dbo.TipoUsuario WHERE Id = @Id_TipoUsuario

	insert into UsuarioIAEPublishing
	(
		Usuario_Login,
		Usuario_Password,
		Usuario_FechaUltimaModPass,
		Usuario_Nombre,
		Usuario_SegundoNombre,
		Usuario_Apellido,
		Usuario_Iniciales,
		Usuario_Email,
		Usuario_EmailAlternativo,
		Usuario_Telefono,
		Usuario_Celular,
		Aprobado_IAEP,
		Usuario_Activo,
		Usuario_Bloqueado,
		Usuario_CantIntentosFallidos,
		ExcentoDoNotCopy,
		Id_TipoDocumento,
		NumeroDocumento,
		Id_TipoUsuario,
		PagoDiferido,
		RestoParametrosSeguridad,
		Usuario_UsuarioNT,
		Genero,
		Escuela,
		Facultad,
		Cargo,
		PaginaWeb
	)
	values
	(
		@Usuario_Login,
		@Usuario_Password,
		@Usuario_FechaUltimaModPass,
		@Usuario_Nombre,
		@Usuario_SegundoNombre,
		@Usuario_Apellido,
		@Usuario_Iniciales,
		@Usuario_Email,
		@Usuario_EmailAlternativo,
		@Usuario_Telefono,
		@Usuario_Celular,
		@Aprobado_IAEP,
		/*@Usuario_Activo*/ 1,
		@Usuario_Bloqueado,
		@Usuario_CantIntentosFallidos,
		@ExcentoDoNotCopy,
		@Id_TipoDocumento,
		@NumeroDocumento,
		@Id_TipoUsuario,
		@PagoDiferido,
		@RestoParametrosSeguridad,
		@Usuario_UsuarioNT,
		@Genero,
		@Escuela,
		@Facultad,
		@Cargo,
		@PaginaWeb
	)
	-- Valido la longitud de la contaseña
	IF EXISTS ( select * from parametroSeguridad where ParametroSeguridad_Id = 1 and parametroSeguridad_PasswordLongMinima > len(@Usuario_Password))
	BEGIN
		RAISERROR ('PasswordCorta',16,1)	
	END
END
IF @@ERROR > 0 
	ROLLBACK TRANSACTION

SELECT isnull(@@IDENTITY,0)
COMMIT TRANSACTION
