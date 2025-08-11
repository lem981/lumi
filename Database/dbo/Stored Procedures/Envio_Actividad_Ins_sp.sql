
CREATE PROC [dbo].[Envio_Actividad_Ins_sp] 
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
	@IdSiplac int,
    @Horario varchar(20),
    @Titulo varchar(255),
    @FechaAlta datetime
AS 
	INSERT INTO [dbo].[Envio_Actividad] ([IdBloque], [IdEnvio], IdSiplac, Horario, Titulo, FechaAlta)
	SELECT @IdBloque, @IdEnvio, @IdSiplac, @Horario, @Titulo , @FechaAlta
	
	SELECT SCOPE_IDENTITY()
	
