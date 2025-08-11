
CREATE PROC [dbo].[Envio_GestionDeCambio_Del_sp] 
    @IdGestionDeCambio int,
    @IdEnvio int
AS 
	DELETE
	FROM   [dbo].[Envio_GestionDeCambio]
	WHERE  [IdGestionDeCambio] = @IdGestionDeCambio
	       AND [IdEnvio] = @IdEnvio
