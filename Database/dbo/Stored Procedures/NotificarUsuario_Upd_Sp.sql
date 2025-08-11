
CREATE PROCEDURE dbo.NotificarUsuario_Upd_Sp
@iD INT
AS
UPDATE NotificarUsuario SET Enviado = 1, FechaEnvio = GETDATE() 
WHERE ID = @iD
