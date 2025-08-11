CREATE PROCEDURE [dbo].[Envio_Get_Ultimo_Modulo_sp]
@IdPrograma INT,
@IdEnvio INT
AS

SELECT TOP 1 e.[CampusVirtual], e.[IdEnvio], e.[FechaCreacion], e.[Materia], e.[Modulo], e.[Edicion], e.[Programa], e.[IdEstado], e.[FechaEstado] , e.LineaPrograma, e.TipoPrograma, e.IdPrograma, e.IdModulo, e.IdMateria, e.IdLineaPrograma, e.IdTipoPrograma, e.MotivoUltimoRechazo, e.UsuarioCreacion, e.UsuarioSecretaria,e.UsuarioModificacion, e.LinkFrontEnd ,e.[VersionCarpeta], e.[LinkOneDrive], e.[UnicoModulo], e.[UrlAulaVirtual], e.[PasswordAulaVirtual], (SELECT TOP 1 [IdEstadoViejo] FROM [dbo].[Envio_Estado_Log] WHERE ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) ORDER BY Fecha DESC) AS 'EstadoAnterior'  FROM dbo.Envio_Bloque eb
	INNER JOIN dbo.Envio e ON e.IdEnvio = eb.IdEnvio
WHERE e.IdPrograma = @IdPrograma
ORDER BY eb.Fecha DESC
