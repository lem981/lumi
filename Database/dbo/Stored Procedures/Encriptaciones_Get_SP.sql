CREATE PROCEDURE [dbo].[Encriptaciones_Get_SP]
@id INT
AS
SELECT * FROM Encriptaciones where id = @id

