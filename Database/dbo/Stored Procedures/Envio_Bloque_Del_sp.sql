CREATE PROC [dbo].[Envio_Bloque_Del_sp] 
    @IdBloque int
AS 
	DELETE
	FROM   [dbo].[Envio_Bloque]
	WHERE  [IdBloque] = @IdBloque
