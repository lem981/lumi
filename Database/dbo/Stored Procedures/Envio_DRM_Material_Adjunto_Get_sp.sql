CREATE PROC [dbo].[Envio_DRM_Material_Adjunto_Get_sp] 
   @IdMaterial INT
    
    
AS 
	SELECT [IdMaterial], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], EnCarpeta, Enviado, IdSiplac, LinkSingleClick, Comentario, Peso, em.Documento,
			tm.id 'TipoMaterialId', tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', AdjuntoOriginal , ma.Codigo, ma.Titulo  --ma.DocumentoNombre 'AdjuntoOriginal'
	FROM   [dbo].[Envio_DRM_Material_Adjunto] em	left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 	
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
