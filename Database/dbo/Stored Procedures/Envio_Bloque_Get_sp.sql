CREATE PROC [dbo].[Envio_Bloque_Get_sp] 
    @IdBloque INT,
    @IdEnvio INT
AS 
	SELECT [IdBloque], [IdEnvio], [Terminado], [Titulo], [Materia], [Area], [Turno], [Fecha], IdSiplac,  Aula, Horario, Peso, [Equipo], TipoBloque
	FROM   [dbo].[Envio_Bloque] 
	WHERE  ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
