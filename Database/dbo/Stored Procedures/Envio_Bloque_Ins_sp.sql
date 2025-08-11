CREATE PROC [dbo].[Envio_Bloque_Ins_sp] 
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
	@TipoBloque varchar(255)
AS 
	INSERT INTO [dbo].[Envio_Bloque] ([IdEnvio], [Terminado], [Titulo], [Materia], [Area], [Turno], [Fecha], IdSiplac, Aula, horario, Peso, [Equipo], TipoBloque)
	SELECT @IdEnvio, @Terminado, @Titulo, @Materia, @Area, @Turno, @Fecha, @IdSiplac, @Aula, @Horario, @Peso, @Equipo,@TipoBloque
	
	SELECT SCOPE_IDENTITY()	
