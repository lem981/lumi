
CREATE PROC [dbo].[Envio_Material_Adjunto_Get_sp] 
    @IdMaterial INT,
    @IdActividad INT,
    @IdBloque INT,
    @IdEnvio INT
AS 
	SELECT [IdMaterial], [IdActividad], [IdBloque], [IdEnvio], [NombreAdjunto], [ReferenciaAlDocumento], Enviado, IdSiplac, LinkSingleClick, tm.Descripcion 'TiPoMaterial', o.Descripcion 'origen', ma.DocumentoNombre 'AdjuntoOriginal'
	FROM   [dbo].[Envio_Material_Adjunto] em left join MaterialAcademico ma on em.IdSiplac  = ma.Id
										left join TiPoMaterial tm on tm.Id = ma.Id_tipoMaterial
										left join origen o on o.id = ma.Id_origen 
	WHERE  ([IdMaterial] = @IdMaterial OR @IdMaterial IS NULL) 
	       AND ([IdActividad] = @IdActividad OR @IdActividad IS NULL) 
	       AND ([IdBloque] = @IdBloque OR @IdBloque IS NULL) 
	       AND ([IdEnvio] = @IdEnvio OR @IdEnvio IS NULL) 
