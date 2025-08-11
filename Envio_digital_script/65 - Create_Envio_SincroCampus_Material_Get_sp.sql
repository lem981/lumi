USE [Lumini_DB_Test]
GO

/****** Object:  StoredProcedure [dbo].[Envio_SincroCampus_Material_Get_sp]    Script Date: 12/18/2015 09:37:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROC [dbo].[Envio_SincroCampus_Material_Get_sp] 
    @IdActividad INT,
    @IdBloque INT,
    @Culture varchar(5)
AS
 
	SELECT m.IdMaterial, m.IdSiplac, m.Peso, m.AdjuntoOriginal
	        , ma.Titulo, ma.Codigo, ori.Descripcion AS 'Origen'
	        ,CASE @Culture WHEN 'es' THEN tm.Descripcion ELSE tm.DescripcionIngles END AS 'Tipo'
	        , isnull( mc.Eliminado, 0 ) 'Eliminado', isnull( mc.Agregado, 0 ) 'Agregado', isnull(mc.AtributoModificado,0) 'AtributoModificado'
	        , m.LinkSingleClick , m.EnCarpeta,m.Comentario,
			CAST((	 isnull((SELECT top 1 1 FROM envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, em.FechaCreacion)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    em.FechaCreacion > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and m.IdMaterial = em.IdMaterial
					and ee.IdEstadoNuevo=7), 0 ) ) AS BIT )  'GestionDeCambioPendiente'
			FROM   [dbo].[Envio_Material] m 
			left join MaterialAcademico ma on m.IdSiplac  = ma.Id	
			left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
			left join Origen ori on ori.Id = ma.Id_Origen		
			left join (SELECT mcaux.Eliminado, mcaux.Agregado, mcaux.idmaterial, mcaux.AtributoModificado 
					   FROM ( SELECT idMaterial, max(fechaCreacion) f
							  FROM Envio_MaterialCambio
						      GROUP BY idMaterial ) aux
							  inner join Envio_MaterialCambio mcaux on ( aux.idmaterial = mcaux.idmaterial and aux.f = mcaux.fechacreacion)
							) mc on m.IdMaterial = mc.IdMaterial														
	WHERE  (m.IdActividad = @IdActividad OR @IdActividad IS NULL) 
	       AND (m.IdBloque = @IdBloque OR @IdBloque IS NULL) 


GO


