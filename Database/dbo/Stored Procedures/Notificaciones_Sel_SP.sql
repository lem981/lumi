CREATE PROCEDURE [dbo].[Notificaciones_Sel_SP]
AS
SELECT * FROM Notificaciones n
	INNER JOIN dbo.DRM_validacion v ON v.IdDRM = n.IdDRM
WHERE v.FechaLiminite >= GETDATE()

