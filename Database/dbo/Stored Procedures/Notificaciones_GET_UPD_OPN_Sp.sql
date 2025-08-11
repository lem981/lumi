
CREATE PROCEDURE [dbo].[Notificaciones_GET_UPD_OPN_Sp]
AS
SELECT idDRM FROM Notificaciones WHERE ActualizarOPN = 1
