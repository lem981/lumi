CREATE PROC [dbo].[Envio_Material_GetByID_sp] 
    @IdMaterial INT
AS 
	SELECT [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], EnCarpeta, Enviado, IdSiplac, LinkSingleClick, Comentario, Peso,
			tm.id 'TipoMaterialId', tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', AdjuntoOriginal , ma.Codigo, ma.Titulo  --ma.DocumentoNombre 'AdjuntoOriginal'
	FROM   [dbo].[Envio_Material] em	left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 	
	WHERE  [IdMaterial] = @IdMaterial

