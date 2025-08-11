

CREATE PROC [dbo].[Envio_Material_Adjunto_Upd_sp] 
    @IdMaterial int,
    @IdActividad int,
    @IdBloque int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(200),
	@Enviado bit,
	@LinkSingleClick varchar(500),
	@IdSiplac int,
	@AdjuntoOriginal varchar(200)
AS 
	UPDATE [dbo].[Envio_Material_Adjunto]
	SET    [IdActividad] = @IdActividad, [IdBloque] = @IdBloque, [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, 
	[ReferenciaAlDocumento] = @ReferenciaAlDocumento, [Enviado] = @Enviado, [LinkSingleClick] = @LinkSingleClick, [IdSiplac] = @IdSiplac, [AdjuntoOriginal]=@AdjuntoOriginal
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdActividad] = @IdActividad
	       AND [IdBloque] = @IdBloque
	       AND [IdEnvio] = @IdEnvio
