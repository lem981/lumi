CREATE PROCEDURE [dbo].[UsuarioIAEPublishing_Del_sp]
@iUsuario_ID int 
AS
Update UsuarioIAEPublishing
SET Usuario_Activo = 0
where
	Usuario_ID = @iUsuario_ID
