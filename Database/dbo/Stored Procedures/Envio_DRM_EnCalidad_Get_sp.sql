CREATE PROC [dbo].[Envio_DRM_EnCalidad_Get_sp] 
    
AS 
	SELECT *,-1 as 'EstadoAnterior'
	FROM   [dbo].[Envio_DRM] 
	WHERE
	IdEstado=2 OR
	IdEstado=4 OR  
	IdEstado = 8 OR  
	IdEstado = 9 
	
