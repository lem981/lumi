CREATE PROC [dbo].[Envio_Profesor_Get_sp] 
    @IdEnvio INT,
    @IdActividad INT,
    @IdBloque INT,
    @IdProfesor INT	
AS 
	DECLARE @FechaEnviado DATETIME
	SET @FechaEnviado = (SELECT el.Fecha FROM dbo.Envio e inner join dbo.Envio_Estado_Log el on e.IdEnvio=el.IdEnvio where el.IdEstadoNuevo=7 and e.IdEnvio=@IdEnvio)
	SELECT IdEnvio, IdActividad, IdBloque, IdProfesor, IdSiplac, Apellido, Nombre, Titulo,
	CAST(CASE WHEN FechaAlta >= ISNULL(@FechaEnviado,GETDATE()) AND DATEADD(mm, 1, FechaAlta)>GETDATE() THEN 1 ELSE 0 END AS BIT) 'EsNuevo', Documento, TipoDocumento, ADNickName,FechaAlta, Dedicacion
	FROM   [dbo].[Envio_Profesor]  
	WHERE  (IdEnvio = @IdEnvio OR @IdEnvio IS NULL) 
	       AND (IdActividad = @IdActividad OR @IdActividad IS NULL) 
	       AND (IdBloque = @IdBloque OR @IdBloque IS NULL) 
	       AND (IdProfesor = @IdProfesor OR @IdProfesor IS NULL)   
	       
