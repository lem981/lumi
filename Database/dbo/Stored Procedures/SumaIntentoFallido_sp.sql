CREATE PROCEDURE [dbo].[SumaIntentoFallido_sp]
	@vcUsuario_Login varchar(50)
As	
Declare @CantIntentos int
Update
	UsuarioIAEPublishing 
Set
	@CantIntentos = Usuario_CantIntentosFallidos = Usuario_CantIntentosFallidos + 1
Where 
	UPPER(Usuario_Login) = UPPER(@vcUsuario_Login)

If  @CantIntentos > (Select ParametroSeguridad_CantReintentos From ParametroSeguridad Where ParametroSeguridad_Id = 1)
Begin
	Update
		UsuarioIAEPublishing 
	Set
		Usuario_Bloqueado=1
	Where
		UPPER(Usuario_Login) = UPPER(@vcUsuario_Login)
End
