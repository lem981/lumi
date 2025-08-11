

CREATE PROCEDURE dbo.DecidirResultado_Get_Sp
@id int
AS
SELECT * FROM DecidirResultado 
WHERE ID = @id

