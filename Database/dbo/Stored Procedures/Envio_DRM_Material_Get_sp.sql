CREATE PROC [dbo].[Envio_DRM_Material_Get_sp] 
    @IdMaterial INT,
    @IdEnvio INT
AS 
	SELECT [IdMaterial], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], EnCarpeta, Enviado, IdSiplac, LinkSingleClick, Comentario, Peso,
			tm.id 'TipoMaterialId', tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', AdjuntoOriginal , ma.Codigo, ma.Titulo, em.Documento, em.Copias, em.IdPedidoDetalle
	FROM   [dbo].[Envio_DRM_Material] em	left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 	
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
	       
