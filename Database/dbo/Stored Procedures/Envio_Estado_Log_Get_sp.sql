	
CREATE PROC [dbo].[Envio_Estado_Log_Get_sp] 
    @IdEstadoLog INT
AS 
	SELECT [IdEstadoLog], [IdEstadoNuevo], [IdEstadoViejo], [Usuario], [Fecha] 
	FROM   [dbo].[Envio_Estado_Log] 
	WHERE  ([IdEstadoLog] = @IdEstadoLog OR @IdEstadoLog IS NULL) 
