CREATE PROC [dbo].[Envio_Actividad_Del_sp] 
    @IdActividad int
AS 
	DELETE
	FROM   [dbo].[Envio_Actividad]
	WHERE  [IdActividad] = @IdActividad
