
CREATE PROCEDURE dbo.Dear_Get_Sp
@id INT
AS
SELECT * FROM Dear WHERE id = @id
