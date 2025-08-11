

CREATE PROCEDURE dbo.Notificaciones_Upd_SP
@id INT, @FechaEnvio datetime, @enviado bit
AS
UPDATE Notificaciones
SET FechaEnvio = @FechaEnvio, Enviado = @Enviado
WHERE ID = @id

