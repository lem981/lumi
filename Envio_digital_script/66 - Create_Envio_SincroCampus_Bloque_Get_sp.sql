USE [Lumini_DB_Test]
GO

/****** Object:  StoredProcedure [dbo].[Envio_SincroCampus_Bloque_Get_sp]    Script Date: 12/18/2015 09:37:15 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



CREATE PROC [dbo].[Envio_SincroCampus_Bloque_Get_sp] 
	@IdPrograma int,
	@IdModulo int,
	@IdMateria int,
	@FechaIni datetime,
	@FechaFin datetime,
	@IdBloque int
AS 
	SELECT Envio.IdEnvio,Envio.VersionCarpeta, Envio_Bloque.IdBloque, Envio_Bloque.IdSiplac, [Titulo], Envio_Bloque.Materia, Envio_Bloque.Area, [Fecha], Turno, 
		   Envio_Bloque.Aula, Envio_Bloque.Horario, CAST( COUNT(DISTINCT IdMaterial) AS INT ) CantidadMateriales,  
		   CAST( isnull(Envio_Bloque.Peso,0) AS INT ) PesoTotal,
		   CAST((	SELECT isnull((SELECT top 1 1 FROM envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, em.FechaCreacion)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    em.FechaCreacion > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and envio_bloque.IdBloque = em.IdBloque
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioPendiente',
					
			CAST((	SELECT isnull((SELECT top 1 1 FROM Envio_GestionDeCambio gdc 
					inner join Envio_Estado_log ee on gdc.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, gdc.Fecha)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    gdc.Fecha > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and gdc.Procesada=1
					AND gdc.IdEnvio = Envio.IdEnvio
					and envio_bloque.IdSiplac = gdc.IdBloqueSiplac
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioBloquePendiente',
							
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
	AND envio.IdEstado in (2,3,4,7,8,9,10) -- -- estado enviado,aprobación solicitada y pre aprobacion solicitada
	GROUP BY Envio.IdEnvio, Envio_Bloque.IdBloque, [Titulo], Envio_Bloque.Materia, [Fecha], Turno, Envio_Bloque.Aula, Envio_Bloque.Horario,Envio_Bloque.Peso,Envio_bloque.IdSiplac, Envio.VersionCarpeta, Envio_Bloque.Area
	ORDER BY Fecha asc



GO


