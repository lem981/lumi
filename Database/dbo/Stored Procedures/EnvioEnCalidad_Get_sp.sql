CREATE PROC [dbo].[EnvioEnCalidad_Get_sp] 
    
AS 
	SELECT *,-1 as 'EstadoAnterior'
	FROM   [dbo].[Envio] 
	WHERE
	IdEstado=2 OR
	IdEstado=4 OR  
	IdEstado = 8 OR  
	IdEstado = 9 
	
