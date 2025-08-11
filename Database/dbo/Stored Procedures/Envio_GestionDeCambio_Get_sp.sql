
CREATE PROC [dbo].[Envio_GestionDeCambio_Get_sp] 
    @IdGestionDeCambio INT,
    @IdEnvio INT
AS 
	SELECT [IdGestionDeCambio], [IdEnvio], [IdSiplac], [Procesada],IdBloqueSiplac, Fecha, TipoGC
	FROM   [dbo].[Envio_GestionDeCambio] 
	WHERE  ([IdGestionDeCambio] = @IdGestionDeCambio OR @IdGestionDeCambio IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
