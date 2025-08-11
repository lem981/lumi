CREATE PROCEDURE [dbo].[Envio_Bloque_Get_Fechas_sp]
	@fechadesde datetime,
	@fechahasta datetime
AS 
	SELECT [IdBloque], [IdEnvio], [Terminado], [Titulo], [Materia], [Area], [Turno], [Fecha], IdSiplac,  Aula, Horario, Peso, [Equipo]
	FROM   [dbo].[Envio_Bloque] eb
	WHERE  
	eb.Fecha BETWEEN ISNULL(@fechadesde,eb.Fecha) AND ISNULL(@fechahasta,eb.Fecha)
	AND (eb.[Equipo] IS NOT NULL OR eb.[Equipo] != '')
	ORDER BY eb.Fecha
