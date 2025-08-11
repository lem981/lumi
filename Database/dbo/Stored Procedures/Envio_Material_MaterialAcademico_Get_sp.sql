
CREATE PROC [dbo].[Envio_Material_MaterialAcademico_Get_sp] 
    @IdSiplac  INT
AS 
	SELECT DocumentoNombre 'AdjuntoOriginal'
	FROM   MaterialAcademico	
	WHERE  Id = @IdSiplac
