
CREATE PROC [dbo].[Envio_SincroCampus_BloquePorMateria_Get_sp] 
	@IdPrograma int,
	@IdModulo int,
	@Materia nvarchar(max),
	@Area nvarchar(max)
AS 
	SELECT Envio.IdEnvio,
		   Envio.VersionCarpeta, 
		   Envio_Bloque.IdBloque, 
		   Envio_Bloque.IdSiplac, 
		   [Titulo], 
		   Envio_Bloque.Materia, 
		   Envio_Bloque.Area, 
		   [Fecha], 
		   Turno, 
		   Envio_Bloque.Aula, 
		   Envio_Bloque.Horario, 
		   Envio_Bloque.Equipo,
		   CAST( COUNT(DISTINCT IdMaterial) AS INT ) CantidadMateriales,  
		   CAST( isnull(Envio_Bloque.Peso,0) AS INT ) PesoTotal,
		   CAST((	SELECT isnull((SELECT top 1 1 FROM envio_materialCambio (nolock) em 
					inner join Envio_Estado_log (nolock) ee on em.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, em.FechaCreacion)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    em.FechaCreacion > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and envio_bloque.IdBloque = em.IdBloque
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioPendiente',
					
			CAST((	SELECT isnull((SELECT top 1 1 FROM Envio_GestionDeCambio (nolock) gdc 
					inner join Envio_Estado_log (nolock) ee on gdc.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, gdc.Fecha)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    gdc.Fecha > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and gdc.Procesada=1
					AND gdc.IdEnvio = Envio.IdEnvio
					and envio_bloque.IdSiplac = gdc.IdBloqueSiplac
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioBloquePendiente',
							
			isnull(( SELECT stuff((SELECT  '|'+ Titulo  
				FROM  envio_materialCambio (nolock) em 
					inner join Envio_Estado_log ee (nolock) on em.idEnvio = ee.Idenvio
					WHERE DATEADD(mm, 1, getdate()) < em.FechaCreacion
					and ee.Fecha > em.FechaCreacion
					and envio_bloque.IdBloque = em.IdBloque
					and em.eliminado = 1
				FOR XML PATH('')), 1,1, '') ), '') 'MaterialesEliminados'
		  
	FROM   [dbo].[Envio_Bloque] (nolock)
			INNER JOIN Envio (nolock) ON  [Envio_Bloque].IdEnvio = Envio.IdEnvio
			LEFT JOIN Envio_Material (nolock)  ON  Envio_Material.IdBloque = Envio_Bloque.IdBloque
	WHERE  Envio.IdPrograma = @IdPrograma
	AND  Envio.IdModulo = @IdModulo
	AND Envio_Bloque.Materia = @Materia
	AND Envio_Bloque.Area = @Area
	AND envio.IdEstado in (2,3,4,7,8,9,10) -- -- estado enviado,aprobación solicitada y pre aprobacion solicitada
	GROUP BY Envio.IdEnvio, Envio_Bloque.IdBloque, [Titulo], Envio_Bloque.Materia, [Fecha], Turno, Envio_Bloque.Aula, Envio_Bloque.Horario,Envio_Bloque.Peso,Envio_bloque.IdSiplac, Envio.VersionCarpeta, Envio_Bloque.Area,Envio_Bloque.Equipo
	ORDER BY Fecha asc



