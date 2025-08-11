
CREATE PROCEDURE dbo.NotificarUsuario_Sel_SP
AS
SELECT NU.id,UP.Usuario_Nombre PrimerNombre, UP.Usuario_SegundoNombre SegundoNombre,UP.Usuario_Apellido Apellidos,TU.DESCRIPCION TipoUsuarioDescripcion
FROM NotificarUsuario NU
INNER JOIN USUARIOIAEPUBLISHING UP ON NU.id_Usuario = UP.Usuario_ID
INNER JOIN TIPOUSUARIO TU ON UP.ID_TIPOUSUARIO = TU.ID
WHERE NU.ENVIADO = 0
