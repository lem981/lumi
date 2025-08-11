CREATE PROCEDURE [dbo].[UsuarioIAEPublishing_by_Login_Get_sp]
	@vcUsuario_Login varchar(50)
AS
Select
	*
From
	UsuarioIAEPublishing
Where
	Usuario_Login = @vcUsuario_Login
