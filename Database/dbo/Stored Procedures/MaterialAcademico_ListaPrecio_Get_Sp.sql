
CREATE PROCEDURE dbo.MaterialAcademico_ListaPrecio_Get_Sp
@id INT
AS
SELECT * FROM MaterialAcademico_ListaPrecio WHERE id = @id
