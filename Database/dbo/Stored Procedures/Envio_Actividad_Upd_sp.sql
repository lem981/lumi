CREATE PROC [dbo].[Envio_Actividad_Upd_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
	@IdSiplac int,
    @Horario varchar(20),
    @Titulo varchar(255)
AS 
	UPDATE [dbo].[Envio_Actividad]
	SET    [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [IdSiplac] = @IdSiplac, [Horario] = @Horario, [Titulo] = @Titulo, FechaAlta= GETDATE()
	WHERE  [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio	

