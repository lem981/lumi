
CREATE PROC [dbo].[Envio_DRM_Estado_Log_Get_sp] 
    @IdEstadoLog INT
AS 
	SELECT [IdEstadoLog], [IdEstadoNuevo], [IdEstadoViejo], [Usuario], [Fecha] 
	FROM   [dbo].[Envio_DRM_Estado_Log] 
	WHERE  ([IdEstadoLog] = @IdEstadoLog OR @IdEstadoLog IS NULL) 
	
