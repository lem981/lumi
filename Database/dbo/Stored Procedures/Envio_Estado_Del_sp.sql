
CREATE PROC [dbo].[Envio_Estado_Del_sp] 
    @IdEstado int
AS 
	DELETE
	FROM   [dbo].[Envio_Estado]
	WHERE  [IdEstado] = @IdEstado
