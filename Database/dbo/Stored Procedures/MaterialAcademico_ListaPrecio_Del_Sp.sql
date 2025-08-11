
CREATE PROCEDURE dbo.MaterialAcademico_ListaPrecio_Del_Sp
@id INT
AS
DELETE MaterialAcademico_ListaPrecios WHERE id = @id
