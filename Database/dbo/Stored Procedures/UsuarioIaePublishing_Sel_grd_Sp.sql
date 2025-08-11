CREATE PROCEDURE [dbo].[UsuarioIaePublishing_Sel_grd_Sp]
	@nombre varchar(100),
	@apellido varchar(100),
	@email varchar(max),
	@isActivo int,
	@isBloqueado int,
	@isAprobado int,
	@isPagoDiferido int,
	@idTipoUsuario int
	
AS
SELECT 
	Usuario_id,
	Usuario_Login uLogin,
	Usuario_Nombre Nombre,
	usuario_SegundoNombre SegundoNombre,
	Usuario_Apellido Apellido,
	Usuario_EMail Mail,
	Usuario_Telefono Telefono,
	Usuario_Celular Celular,
	Usuario_CantIntentosFallidos IntentosFallidos,
	Usuario_Activo isActivo,
	Usuario_Bloqueado isBloqueado,
	Aprobado_IAEP isAprobado,
	Uiae.ExcentoDoNotCopy isExcento,
	PagoDiferido isPagoDiferido,
	Tu.Descripcion TipoUsuario,	
	Tu.id idTipoUsuario
	
FROM UsuarioIAEPublishing Uiae
INNER JOIN TipoUsuario Tu on Uiae.id_TipoUsuario = Tu.id
WHERE (@nombre = '' or ( Usuario_Nombre = @nombre ))
AND (@apellido = '' or ( Usuario_Apellido = @apellido ))
AND (@email = '' or ( Usuario_EMail = @email ))
AND (@isActivo = 2 or ( Usuario_Activo = cast( @isActivo as bit )))
AND (@isBloqueado = 2 or ( Usuario_Bloqueado = cast( @isBloqueado as bit )))
AND (@isAprobado = 2 or ( Aprobado_IAEP = cast( @isAprobado as bit )))
AND	(@isPagoDiferido = 2 or ( PagoDiferido = cast( PagoDiferido as bit )))
AND (@idTipoUsuario =0 or ( Id_TipoUsuario = @idTipoUsuario ))
ORDER BY Usuario_Nombre,Usuario_SegundoNombre,Usuario_Apellido 
