CREATE PROCEDURE [dbo].[CheckUsuarioPassword_sp]
	@vcUsuario varchar(50),
	@vcPassword	varchar(200),
	@bExiste bit output,
	@bBloqueado bit output,
	@bCaduco bit output,
	@bPassIncorrecta bit output,
	@bActivo bit OUTPUT,
	@bAprobado BIT OUTPUT
AS
Declare @dtUsuario_FechaUltimaModPass datetime
Declare @vcUsuario_Password varchar(200)
Declare @id_TipoUsuario int


Set @bBloqueado = 0
Set @bCaduco = 0
Set @bPassIncorrecta = 0
Set @bActivo = 1
Set @bExiste = 1
SET @bAprobado = 1

If (Not Exists(Select 1 From UsuarioIAEPublishing Where UPPER(Usuario_Login) = UPPER(@vcUsuario)))
Begin
	Set @bExiste = 0
End
Else
Begin
	Select
		@bBloqueado = Usuario_Bloqueado,
		@dtUsuario_FechaUltimaModPass = Usuario_FechaUltimaModPass,
		@vcUsuario_Password = Usuario_Password,
		@bActivo = Usuario_Activo,
		@bAprobado = Aprobado_IAEP,
		@id_TipoUsuario=id_tipousuario
	From
		UsuarioIAEPublishing 
	Where
		UPPER(Usuario_Login) = UPPER(@vcUsuario)


		SET @bAprobado = 1
		If @bActivo = 1 and @vcUsuario <> ''
		Begin
			If @bBloqueado = 0 and @vcUsuario <> ''
			BEGIN
				If @vcPassword = @vcUsuario_Password
				Begin
					If datediff(day,@dtUsuario_FechaUltimaModPass,getdate())  > (SELECT ParametroSeguridad_PasswordExpiracion FROM ParametroSeguridad  WHERE ParametroSeguridad_Id=1)
					Begin
						/*
							Password caducada
						*/
						Set @bCaduco=1
					End
					Else
					Begin
						/*
							Todo OK
							Restaura la información de logueo del Usuario
						*/
						Update
							UsuarioIAEPublishing 
						Set
							Usuario_CantIntentosFallidos = 0 
						Where
							Usuario_Login = @vcUsuario 
							and Usuario_Password = @vcPassword 
							and Usuario_CantIntentosFallidos <> 0
					End
				End
				Else
				Begin
					/*
						Mal la password
						Suma un intento fallido
					*/
					
					Set @bPassIncorrecta=1 
					Execute SumaIntentoFallido_sp @vcUsuario
				End
			End
		End
	End
