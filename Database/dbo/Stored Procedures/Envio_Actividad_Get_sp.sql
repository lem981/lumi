CREATE PROC [dbo].[Envio_Actividad_Get_sp] 
    @IdActividad INT,
    @IdBloque INT,
    @IdEnvio INT   
AS 
	DECLARE @FechaEnviado DATETIME
	SET @FechaEnviado = (SELECT el.Fecha FROM dbo.Envio e inner join dbo.Envio_Estado_Log el on e.IdEnvio=el.IdEnvio where el.IdEstadoNuevo=7 and e.IdEnvio=@IdEnvio)
	SELECT [IdActividad], [IdBloque], [IdEnvio], IdSiplac, Horario, Titulo,
	CAST(CASE WHEN FechaAlta >= ISNULL(@FechaEnviado,GETDATE()) AND DATEADD(mm, 1, FechaAlta)>GETDATE() THEN 1 ELSE 0 END AS BIT) 'EsNueva' ,FechaAlta
	FROM   [dbo].[Envio_Actividad] 
	WHERE  ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	ORDER BY Horario
	
	
