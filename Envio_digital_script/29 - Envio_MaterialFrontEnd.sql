EXEC BorrarProcedure  'Envio_MaterialFrontEnd_Get_sp'
GO
CREATE PROC [dbo].Envio_MaterialFrontEnd_Get_sp 
    @IdActividad INT,
    @IdBloque INT
AS 
	SELECT m.Peso, m.AdjuntoOriginal , ma.Titulo, ma.Codigo, tm.Descripcion 'Tipo', isnull( mc.Eliminado, 0 ) 'Eliminado', isnull( mc.Agregado, 0 ) 'Agregado', m.LinkSingleClick ,m.EnCarpeta,m.Comentario,
	CAST((	 isnull((SELECT top 1 1 FROM envio_materialCambio em 
					inner join Envio_Estado_log ee on em.idEnvio = ee.Idenvio
					WHERE  DATEADD(mm, 1, em.FechaCreacion)  > getdate() -- la fecha de la gestion de cambio + 30 dias >dia de hoy
					and    em.FechaCreacion > ee.Fecha   -- la fecha de la gestion de cambio > fecha en la que se paso el envío a estado enviado
					and m.IdMaterial = em.IdMaterial), 0 ) ) AS BIT )  'GestionDeCambioPendiente'
	FROM   [dbo].[Envio_Material] m 
			left join MaterialAcademico ma on m.IdSiplac  = ma.Id	
			left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial		
			left join Envio_MaterialCambio  mc on m.IdMaterial = mc.IdMaterial														
	WHERE  (m.IdActividad = @IdActividad OR @IdActividad IS NULL) 
	       AND (m.IdBloque = @IdBloque OR @IdBloque IS NULL) 
GO


EXEC BorrarProcedure 'Envio_Material_GetByID_sp'
GO

CREATE PROC [dbo].[Envio_Material_GetByID_sp] 
    @IdMaterial INT
AS 
	SELECT [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], [Aperturas], [AperturasSinLimite], [Impresiones], [ImpresionesSinLimite], [CopiaLocal], [FechaCaducidad], [MarcaDeAgua] , EnCarpeta, Enviado, IdSiplac, LinkSingleClick, Comentario, Peso,
			tm.id 'TipoMaterialId', tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', AdjuntoOriginal , ma.Codigo, ma.Titulo  --ma.DocumentoNombre 'AdjuntoOriginal'
	FROM   [dbo].[Envio_Material] em	left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 	
	WHERE  [IdMaterial] = @IdMaterial

GO

