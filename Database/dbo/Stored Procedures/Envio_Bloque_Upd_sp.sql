CREATE PROC [dbo].[Envio_Bloque_Upd_sp] 
    @IdBloque int,
    @IdEnvio int,
    @Terminado bit,
    @Titulo varchar(255),
    @Materia varchar(255),
    @Area varchar(255),
    @Turno int,
    @Fecha datetime,
	@IdSiplac int,
	@Aula varchar(100),
	@Horario varchar(20),
	@Peso bigint,
	@Equipo nvarchar(max),
	@TipoBloque varchar(100)
AS 
	UPDATE [dbo].[Envio_Bloque]
	SET    [IdEnvio] = @IdEnvio, [Terminado] = @Terminado, [Titulo] = @Titulo, [Materia] = @Materia, 
	[Area] = @Area, [Turno] = @Turno, [Fecha] = @Fecha, [IdSiplac] = @IdSiplac, Aula = @Aula, Horario = @Horario, Peso = @Peso, [Equipo] = @Equipo, [TipoBloque] = @TipoBloque
	WHERE  [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
