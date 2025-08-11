
CREATE PROCEDURE dbo.Notificaciones_Upd_Estado_Opn_Sp
@idDRM UNIQUEIDENTIFIER
AS
UPDATE Notificaciones SET ActualizarOPN = 0 WHERE idDRM = @idDRM
