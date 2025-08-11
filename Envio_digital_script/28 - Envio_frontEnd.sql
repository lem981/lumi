EXEC BorrarProcedure  'Envio_Get_FiltrosFrontEnd'
GO

CREATE PROC [dbo].[Envio_Get_FiltrosFrontEnd]  
	@ADNickName varchar(200),
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int
AS 
	SELECT  [Materia], [Modulo], [Programa], [IdEstado],  IdPrograma, IdModulo, IdMateria
	FROM   [dbo].[Envio] INNER JOIN Envio_destinatario ON  Envio.IdEnvio = Envio_destinatario.IdEnvio
	WHERE  [ADNickName] = @ADNickName 
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL) 
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL) 
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL OR [IdMateria] = -1) 
	AND envio.IdEstado=7 -- estado enviado
GO

EXEC BorrarProcedure  'Envio_Get_FiltrosFrontEndEnCalidad_sp'
GO
CREATE PROC [dbo].[Envio_Get_FiltrosFrontEndEnCalidad_sp]
    @ADNickName varchar(200),
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int
AS 
	SELECT  [Materia], [Modulo], [Programa], [IdEstado],  IdPrograma, IdModulo, IdMateria
	FROM   [dbo].[Envio] INNER JOIN Envio_destinatario ON  Envio.IdEnvio = Envio_destinatario.IdEnvio
	WHERE  [ADNickName] = @ADNickName 
	AND ([IdPrograma] = @IdPrograma OR @IdPrograma IS NULL) 
	AND ([IdModulo] = @IdModulo OR @IdModulo IS NULL) 
	AND ([IdMateria] = @IdMateria OR @IdMateria IS NULL OR [IdMateria] = -1) 
	AND envio.IdEstado in (2,3,4,7,8,9,10) --Estado aprobación solicitada y pre aprobación solicitada
GO

EXEC BorrarProcedure  'Envio_BloqueFrontEnd_Get_sp'
GO
CREATE PROC [dbo].Envio_BloqueFrontEnd_Get_sp 
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@FechaIni datetime,
	@FechaFin datetime,
	@IdBloque int
AS 
	SELECT Envio.IdEnvio,Envio.VersionCarpeta, Envio_Bloque.IdBloque, [Titulo], Envio_Bloque.Materia, [Fecha], Turno, 
		   Envio_Bloque.Aula, Envio_Bloque.Horario, CAST( COUNT(DISTINCT IdMaterial) AS INT ) CantidadMateriales,  
		   CAST( isnull(Envio_Bloque.Peso,0) AS INT ) PesoTotal,
		   CAST((	SELECT isnull((SELECT top 1 1 FROM envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, em.FechaCreacion)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    em.FechaCreacion > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and envio_bloque.IdBloque = em.IdBloque), 0 ) ) AS BIT )  'GestionDeCambioPendiente',

			CAST((	SELECT isnull((SELECT top 1 1 FROM Envio_GestionDeCambio gdc 
					inner join Envio_Estado_log ee on gdc.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, gdc.Fecha)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    gdc.Fecha > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and gdc.Procesada=1
					and envio_bloque.IdSiplac = gdc.IdBloqueSiplac), 0 ) ) AS BIT )  'GestionDeCambioBloquePendiente',
			
			isnull(( SELECT stuff((SELECT  '|'+ Titulo  
				FROM  envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE DATEADD(mm, 1, getdate()) < em.FechaCreacion
					and ee.Fecha > em.FechaCreacion
					and envio_bloque.IdBloque = em.IdBloque
					and em.eliminado = 1
				FOR XML PATH('')), 1,1, '') ), '') 'MaterialesEliminados'
		  
	FROM   [dbo].[Envio_Bloque] 
			INNER JOIN Envio ON  [Envio_Bloque].IdEnvio = Envio.IdEnvio
			LEFT JOIN Envio_Material  ON  Envio_Material.IdBloque = Envio_Bloque.IdBloque AND Envio_Material.EnCarpeta=1
	WHERE  Envio.IdPrograma = @IdPrograma
	AND  Envio.IdModulo = @IdModulo
	AND (Envio.IdMateria = @IdMateria OR @IdMateria IS NULL)
	AND (convert(varchar,Envio_Bloque.Fecha , 111) >=  convert(varchar,@FechaIni , 111) OR @FechaIni  IS NULL)
	AND (convert(varchar,Envio_Bloque.Fecha , 111) <=  convert(varchar,@FechaFin , 111) OR @FechaFin  IS NULL)
	AND (Envio_Bloque.IdBloque = @IdBloque  OR @IdBloque  IS NULL)
	AND envio.IdEstado in (2,3,4,7,8,9,10) -- estado enviado ,aprobación solicitada y pre aprobacion solicitada
	GROUP BY Envio.IdEnvio, Envio_Bloque.IdBloque, [Titulo], Envio_Bloque.Materia, [Fecha], Turno, Envio_Bloque.Aula, Envio_Bloque.Horario,Envio_Bloque.Peso, Envio_bloque.IdSiplac, Envio.VersionCarpeta
	ORDER BY Fecha asc
GO


EXEC BorrarProcedure  'Envio_BloqueFrontEndFechas_Get_sp'
GO
CREATE PROC [dbo].[Envio_BloqueFrontEndFechas_Get_sp] 
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@fechaPrimerBloque datetime output,
	@fechaUltimoBloque datetime output,
	@materialExtracurricular varchar(200) output
AS 
	SELECT  @fechaPrimerBloque = MIN(Fecha), @fechaUltimoBloque = MAX(Fecha),  @materialExtracurricular = em.Nombre
	FROM   [dbo].[Envio_Bloque] INNER JOIN Envio ON  [Envio_Bloque].IdEnvio = Envio.IdEnvio
	LEFT JOIN Envio_Material_Extracurricular em ON em.IdEnvio = Envio_Bloque.IdEnvio
	where Envio.IdPrograma = @IdPrograma
	AND Envio.IdModulo = @IdModulo
	AND (Envio.IdMateria = @IdMateria OR @IdMateria IS NULL)
	AND envio.IdEstado in  (2,3,4,7,8,9,10) -- estado enviado,aprobación solicitada y pre aprobacion solicitada
	GROUP BY em.Nombre


GO

EXEC BorrarProcedure  'EnvioEnCalidad_Get_sp'
GO
CREATE PROC [dbo].[EnvioEnCalidad_Get_sp] 
    
AS 
	SELECT *,-1 as 'EstadoAnterior'
	FROM   [dbo].[Envio] 
	WHERE
	IdEstado=2 OR
	IdEstado=4 OR  
	IdEstado = 8 OR  
	IdEstado = 9 
	
GO

EXEC BorrarProcedure  'Envio_Get_Enviados_sp'
GO
CREATE PROC [dbo].[Envio_Get_Enviados_sp] 
    
AS 
	SELECT *,-1 as 'EstadoAnterior'
	FROM   [dbo].[Envio] 
	WHERE IdEstado=7
GO