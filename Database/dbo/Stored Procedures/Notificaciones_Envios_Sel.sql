
CREATE PROCEDURE [dbo].[Notificaciones_Envios_Sel]
@isManual BIT, @usuario VARCHAR(200), @fecha VARCHAR(50) , @titulo VARCHAR(MAX)
AS

SELECT 
		*
FROM
(
	SELECT 
		n.id,
		n.FechaEnvio,
		CASE WHEN drm.idUsuarioPublishing is null THEN userCP.Nombre + ' ' + userCP.Apellido COLLATE SQL_Latin1_General_CP1_CI_AI  ELSE userP.Usuario_Nombre + ' ' + userP.usuario_Apellido  END Usuario,
		CASE WHEN drm.idUsuarioPublishing is null THEN userCP.Email COLLATE SQL_Latin1_General_CP1_CI_AI  ELSE userP.Usuario_email  END Mail,
		CASE WHEN drm.idMaterialAcademico > 0 THEN ma.titulo ELSE drmMA.descripcion END titulo,
		CAST(CASE WHEN (drm.CantidadCopiasPermitidas - drm.CantidadCopiasRealizadas)> 0 THEN 1 ELSE 0 END AS BIT) PermiteImpresion,
		CAST(CASE WHEN (drm.CantidadAperturasPermitidas - drm.CantidadAperturasRealizadas)> 0 THEN 1 ELSE 0 END AS BIT) PermiteLectura,
		(drm.CantidadCopiasPermitidas - drm.CantidadCopiasRealizadas) copiasDisponibles,
		CONVERT(CHAR,drm.FechaLiminite,103) fechaVto,
		CASE WHEN drm.idUsuarioPublishing is null THEN 1 ELSE 0 END isManual,
		n.enviado

	FROM notificaciones n
	INNER JOIN drm_validacion drm on n.iddrm = drm.iddrm
	LEFT JOIN drm_manual_documentos drmMa on drm.idDrmManual = drmMA.id
	LEFT JOIN UsuarioIAEPublishing userP on drm.idUsuarioPublishing = userP.Usuario_Id
	LEFT JOIN Usuario_CPGD userCP on drm.idUsuarioCPGD = userCP.id
	LEFT JOIN MaterialAcademico ma on drm.idMaterialAcademico = ma.id
	WHERE (CASE WHEN drm.idUsuarioPublishing is null THEN 1 ELSE 0  END = @isManual)
) AS T1
WHERE (@fecha = '' OR (CONVERT(CHAR,FechaEnvio,103) LIKE '%' + SUBSTRING(@Fecha,0,11) +'%'))
AND (@usuario = '' OR (usuario LIKE '%' + @usuario + '%'))
AND (@titulo = '' OR (titulo LIKE '%' + @titulo + '%'))
ORDER BY fechaEnvio desc, usuario, titulo


