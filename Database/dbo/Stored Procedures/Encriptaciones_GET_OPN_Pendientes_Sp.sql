CREATE PROCEDURE [dbo].[Encriptaciones_GET_OPN_Pendientes_Sp]
AS
SELECT * FROM Encriptaciones WHERE OpnGenerado = 0
