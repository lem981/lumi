
CREATE PROC [dbo].[Envio_BloqueFrontEndFechas_Get_sp] 
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@fechaPrimerBloque datetime output,
	@fechaUltimoBloque datetime output,
	@materialExtracurricular varchar(200) OUTPUT,
	@linkOneDrive VARCHAR(500) OUTPUT
AS 
	SELECT  @fechaPrimerBloque = MIN(Fecha), @fechaUltimoBloque = MAX(Fecha),  @materialExtracurricular = em.Nombre, @linkOneDrive = E.LinkOneDrive
	FROM   [dbo].[Envio_Bloque] INNER JOIN Envio E ON  [Envio_Bloque].IdEnvio = E.IdEnvio
	LEFT JOIN Envio_Material_Extracurricular em ON em.IdEnvio = Envio_Bloque.IdEnvio
	where E.IdPrograma = @IdPrograma
	AND E.IdModulo = @IdModulo
	AND (E.IdMateria = @IdMateria OR @IdMateria IS NULL)
	AND E.IdEstado in  (2,3,4,7,8,9,10) -- estado enviado,aprobación solicitada y pre aprobacion solicitada
	GROUP BY em.Nombre, E.LinkOneDrive


