
CREATE PROCEDURE dbo.Usuario_CPGD_GET_sp
@id INT	
AS
SELECT * FROM Usuario_CPGD WHERE id = @id
