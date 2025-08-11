
CREATE PROCEDURE dbo.Dear_Del_Sp
@id INT
AS
DELETE Dear WHERE id = @id
