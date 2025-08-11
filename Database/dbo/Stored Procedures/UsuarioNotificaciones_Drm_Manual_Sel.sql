CREATE PROCEDURE [dbo].[UsuarioNotificaciones_Drm_Manual_Sel]
AS

SELECT idUsuarioCPGD,(year(FechaAlta))year,(day(FechaAlta))day,(month(FechaAlta))month  

FROM notificaciones n

INNER JOIN drm_validacion dv ON n.iddrm = dv.iddrm

where	idUsuarioCPGD <> 0
		AND n.actualizarOPN = 0
		AND n.Enviado = 0

GROUP BY idUsuarioCPGD, (year(FechaAlta)),(day(FechaAlta)),(month(FechaAlta))

