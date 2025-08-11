
CREATE PROCEDURE [dbo].[NotificacionesByUserCPGD_Sel]
@UsuarioCPGD INT 
AS
SELECT 
	n.id, drm.idUsuarioCPGD, n.idDRM,drm.cantidadCopiasPermitidas copias, drm.fechaLiminite Vto,
	_user.email,
	CASE WHEN idMaterialAcademico <> 0 THEN ma.titulo ELSE doc.Descripcion END Titulo,
	_user.loggin, drm.drmPassword, _user.Nombre + ' ' + _user.apellido UserName,
	_user.Anio, _user.Programa, _user.Apellido, _user.Nombre
FROM Notificaciones n
	INNER JOIN drm_validacion drm on n.idDRm = drm.iddrm
	INNER JOIN usuario_cpgd _user on drm.idUsuarioCPGD = _user.id
	LEFT JOIN DRM_Manual_documentos doc on drm.idDRmManual = doc.id
	LEFT jOIN MaterialAcademico ma on drm.idMaterialAcademico = ma.id
WHERE n.enviado = 0 AND _user.id = @UsuarioCPGD --AND n.ActualizarOPN = 0
