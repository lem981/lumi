CREATE PROC [dbo].[Envio_DRM_Material_Upd_sp] 
    @IdMaterial int,
    @IdEnvio int,
    @NombreAdjunto varchar(200),
    @ReferenciaAlDocumento varchar(500),
	@Enviado bit,
	@EnCarpeta bit,
	@IdSiplac int,
	@AdjuntoOriginal varchar(200),
	@LinkSingleClick varchar(500),
	@Comentario varchar(200),
	@Peso bigint,
	@Documento [varbinary](max),
	@Copias int,
	@IdPedidoDetalle int

AS 
	UPDATE [dbo].[Envio_DRM_Material]
	SET     [IdEnvio] = @IdEnvio, [NombreAdjunto] = @NombreAdjunto, [ReferenciaAlDocumento] = @ReferenciaAlDocumento, 
		   [Enviado] = @Enviado, [EnCarpeta] = @EnCarpeta,[IdSiplac] = @IdSiplac,
		   [AdjuntoOriginal]=@AdjuntoOriginal,[LinkSingleClick]=@LinkSingleClick, [Comentario] = @Comentario, Peso = @Peso, Documento = @Documento, Copias = @Copias, IdPedidoDetalle = @IdPedidoDetalle
	WHERE  [IdMaterial] = @IdMaterial
	       AND [IdEnvio] = @IdEnvio
