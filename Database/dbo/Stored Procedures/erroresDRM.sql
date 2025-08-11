CREATE PROCEDURE erroresDRM
@retorno BIT OUT
AS
BEGIN

SET @retorno = 0
IF EXISTS(SELECT ID FROM dbo.Notificaciones WHERE Enviado = 0 AND DATEDIFF(HH, FechaAlta, GETDATE()) > 6)
	SET @retorno = 1

END