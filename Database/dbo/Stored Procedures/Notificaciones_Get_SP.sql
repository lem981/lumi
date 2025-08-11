

CREATE PROCEDURE dbo.Notificaciones_Get_SP
@id INT
AS
SELECT * FROM Notificaciones where id = @id

