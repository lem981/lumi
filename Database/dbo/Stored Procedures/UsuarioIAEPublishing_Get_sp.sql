CREATE PROCEDURE [dbo].[UsuarioIAEPublishing_Get_sp]
@iUsuario_ID int 
AS
select
	*
from UsuarioIAEPublishing
where
	Usuario_ID = @iUsuario_ID
